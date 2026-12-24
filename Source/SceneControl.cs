using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace LabVIEW.OpenGL
{
    [ToolboxItem(true), DesignerCategory("Code")]
    public sealed class SceneControl : UserControl
    {
        private readonly object gate=new object();
        private readonly SceneNode root=new SceneNode{Id=0,Parent=-1,Name="Scene"};
        private readonly Dictionary<int,SceneNode> nodes=new Dictionary<int,SceneNode>();
        private int nextId=1;
        private sealed class Light {
            public bool Enabled,Directional;
            public Vec Position;
            public int Color=0xFFFFFF;
            public double Intensity=1;
        }
        private readonly Light[] lights=new Light[8];
        private readonly System.Windows.Forms.Timer timer;
        private IntPtr surface,dc,context;
        private volatile bool requested,running,disposing;
        private volatile string lastError="";
        private long frames;
        private double fps;
        private readonly Stopwatch clock=Stopwatch.StartNew();
        private double previous;
        private Vec target;
        private double yaw=40,pitch=25,distance=12,viewExtent=5;
        private bool grid=true,axes=true;
        private int background=0x182330;
        private double ambient=.28;
        private MouseButtons drag;
        private Point lastMouse;
        public SceneControl() {
            nodes.Add(0,root);
            for(int i=0;i<lights.Length;i++)lights[i]=new Light();
            lights[0].Enabled=true;lights[0].Directional=true;lights[0].Position=new Vec(3,5,4);
            SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.Opaque|ControlStyles.ResizeRedraw|ControlStyles.Selectable,true);
            SetStyle(ControlStyles.OptimizedDoubleBuffer,false);
            BackColor=Color.FromArgb(24,35,48); TabStop=true; Size=new Size(720,500);MinimumSize=new Size(100,100);
            timer=new System.Windows.Forms.Timer{Interval=30};
            timer.Tick+=delegate{if(Visible)Invalidate();};
        }
        protected override CreateParams CreateParams {get{var p=base.CreateParams;p.ClassStyle|=0x20;return p;}}
        [Browsable(false)] public bool IsRunning {get{return running;}}
        [Browsable(false)] public string LastError {get{return lastError;}}
        [Browsable(false)] public long RenderedFrames {get{return Interlocked.Read(ref frames);}}
        [Browsable(false)] public double FrameRate {get{return Interlocked.CompareExchange(ref fps,0,0);}}
        [Browsable(false)] public int ObjectCount {get{lock(gate)return nodes.Count-1;}}
        public void Start(){requested=true;Post(UpdateTimer);}
        public void Stop(){requested=false;Post(UpdateTimer);}
        public void Redraw(){Post(Invalidate);}
        private void Post(Action a) {
            if(disposing||!IsHandleCreated)return;
            try{if(InvokeRequired)BeginInvoke(a);else a();}catch(InvalidOperationException){}
        }
        private SceneNode Find(int id){SceneNode n;if(!nodes.TryGetValue(id,out n))throw new ArgumentException("Unknown object ID: "+id);return n;}
        private SceneNode Editable(int id){if(id==0)throw new ArgumentException("Root ID 0 cannot be removed or reparented.");return Find(id);}
        private int Register(SceneNode node,SceneNode parent) {
            node.Id=checked(nextId++);node.Parent=parent.Id;nodes.Add(node.Id,node);
            foreach(SceneNode child in node.Children)Register(child,node);
            return node.Id;
        }
        private int Attach(int parentId,SceneNode node) {
            lock(gate){SceneNode parent=Find(parentId);int id=Register(node,parent);parent.Children.Add(node);return id;}
        }
        private int Add(int parentId,string name,Mesh mesh){return Attach(parentId,new SceneNode{Name=name??"",Mesh=mesh});}
        public int AddGroup(int parentId,string name){return Add(parentId,name,null);}
        public int AddBox(int parentId,string name,double[] size){Vec v=new Vec(size);return Add(parentId,name,Shapes.Box(v.X,v.Y,v.Z));}
        public int AddSphere(int parentId,string name,double radius,int segments){return Add(parentId,name,Shapes.Sphere(radius,segments));}
        public int AddCylinder(int parentId,string name,double radius,double height,int segments){return Add(parentId,name,Shapes.Cylinder(radius,height,segments,false));}
        public int AddCone(int parentId,string name,double radius,double height,int segments){return Add(parentId,name,Shapes.Cylinder(radius,height,segments,true));}
        public int AddTorus(int parentId,string name,double majorRadius,double minorRadius,int segments){return Add(parentId,name,Shapes.Torus(majorRadius,minorRadius,segments));}
        public int AddMesh(int parentId,string name,double[] vertices,int[] indices){return Add(parentId,name,Shapes.Indexed(vertices,indices));}
        public void SetMesh(int id,double[] vertices,int[] indices){Mesh m=Shapes.Indexed(vertices,indices);lock(gate)Find(id).Mesh=m;}
        public int AddVertexBatch(int parentId,string name,int primitive)
        {
            var batch=new VertexBatch(primitive,new double[0]);
            return Attach(parentId,new SceneNode{Name=name??"",Batch=batch,Lit=false});
        }
        public void SetVertexBatch(int id,double[] vertices)
        {
            lock(gate)
            {
                SceneNode node=Find(id);
                if(node.Batch==null) throw new ArgumentException("Object is not a vertex batch.");
                node.Batch=new VertexBatch(node.Batch.Primitive,vertices);
            }
        }
        public void SetRenderStyle(int id,int blendMode,double size,bool depthTest,bool depthWrite)
        {
            if(blendMode<0 || blendMode>2) throw new ArgumentOutOfRangeException("blendMode","0 opaque, 1 alpha, 2 additive.");
            if(Vec.Check(size)<1 || size>64) throw new ArgumentOutOfRangeException("size","Use 1 to 64 pixels.");
            lock(gate)
            {
                SceneNode node=Find(id);
                node.BlendMode=blendMode;node.PointLineSize=size;
                node.DepthTest=depthTest;node.DepthWrite=depthWrite;
            }
        }
        public void SetLighting(int id,bool enabled) { lock(gate)Find(id).Lit=enabled; }
        public void SetBillboard(int id,bool enabled) { lock(gate)Find(id).Billboard=enabled; }
        public void SetFitBounds(int id,bool enabled) { lock(gate)Find(id).IncludeInFit=enabled; }
        public int LoadModel(int parentId,string filePath){return Attach(parentId,Models.Load(filePath));}
        public void ClearScene(){lock(gate){root.Children.Clear();nodes.Clear();nodes.Add(0,root);root.Translation=new Vec();root.Rotation=Mat.Identity();root.Scale=new Vec(1,1,1);root.Visible=true;root.Mesh=null;root.Batch=null;root.Lit=true;root.Billboard=false;root.IncludeInFit=true;root.BlendMode=0;root.DepthTest=root.DepthWrite=true;root.PointLineSize=1;}}
        private void RemoveTree(SceneNode node){foreach(SceneNode child in node.Children)RemoveTree(child);nodes.Remove(node.Id);}
        public void RemoveObject(int id){lock(gate){var n=Editable(id);Find(n.Parent).Children.Remove(n);RemoveTree(n);}}
        public void SetParent(int id,int parentId) {
            lock(gate){
                SceneNode n=Editable(id),p=Find(parentId);
                for(SceneNode a=p;a!=root;a=Find(a.Parent))if(a==n)throw new ArgumentException("Parent change would create a cycle.");
                if(n.Parent==parentId)return;
                Find(n.Parent).Children.Remove(n);p.Children.Add(n);n.Parent=parentId;
            }
        }
        public int GetParent(int id){lock(gate)return Find(id).Parent;}
        public int[] GetChildren(int id){lock(gate){var c=Find(id).Children;var a=new int[c.Count];for(int i=0;i<a.Length;i++)a[i]=c[i].Id;return a;}}
        public string GetName(int id){lock(gate)return Find(id).Name;}
        public void SetName(int id,string name){lock(gate)Find(id).Name=name??"";}
        public void SetTranslation(int id,double[] xyz){Vec v=new Vec(xyz);lock(gate)Find(id).Translation=v;}
        public void Translate(int id,double[] xyz){Vec v=new Vec(xyz);lock(gate){var n=Find(id);var t=n.Translation+v;n.Translation=new Vec(t.Array());}}
        public double[] GetTranslation(int id){lock(gate)return Find(id).Translation.Array();}
        public void SetRotation(int id,double[] axis,double degrees){var r=Mat.Rotation(new Vec(axis),degrees);lock(gate)Find(id).Rotation=r;}
        public void Rotate(int id,double[] axis,double degrees){var r=Mat.Rotation(new Vec(axis),degrees);lock(gate){var n=Find(id);n.Rotation=Mat.Multiply(n.Rotation,r);}}
        private static Vec ScaleValue(double[] xyz){Vec v=new Vec(xyz);if(v.X==0||v.Y==0||v.Z==0)throw new ArgumentException("Scale components must be nonzero.");return v;}
        public void SetScale(int id,double[] xyz){Vec v=ScaleValue(xyz);lock(gate)Find(id).Scale=v;}
        public void Scale(int id,double[] xyz){Vec v=ScaleValue(xyz);lock(gate){var n=Find(id);n.Scale=ScaleValue(new[]{n.Scale.X*v.X,n.Scale.Y*v.Y,n.Scale.Z*v.Z});}}
        public double[] GetScale(int id){lock(gate)return Find(id).Scale.Array();}
        public void ResetTransform(int id){lock(gate){var n=Find(id);n.Translation=new Vec();n.Rotation=Mat.Identity();n.Scale=new Vec(1,1,1);}}
        public double[] GetLocalMatrix(int id){lock(gate)return Find(id).Local();}
        public double[] GetWorldMatrix(int id){lock(gate){SceneNode n=Find(id);double[] m=n.Local();while(n!=root){n=Find(n.Parent);m=Mat.Multiply(n.Local(),m);}return m;}}
        private static int Rgb(int value){if(value<0||value>0xFFFFFF)throw new ArgumentOutOfRangeException("rgb","Use 0xRRGGBB.");return value;}
        public void SetColor(int id,int rgb){rgb=Rgb(rgb);lock(gate)Find(id).Color=rgb;}
        public void SetMaterial(int id,int rgb,double shininess){rgb=Rgb(rgb);if(Vec.Check(shininess)<0||shininess>128)throw new ArgumentOutOfRangeException("shininess");lock(gate){var n=Find(id);n.Color=rgb;n.Shine=shininess;}}
        public void SetVisible(int id,bool visible){lock(gate)Find(id).Visible=visible;}
        public void SetWireframe(int id,bool wireframe){lock(gate)Find(id).Wireframe=wireframe;}
        public void SetBackground(int rgb){lock(gate)background=Rgb(rgb);}
        public void SetGrid(bool enabled){lock(gate)grid=enabled;}
        public void SetAxes(bool enabled){lock(gate)axes=enabled;}
        public void SetAmbient(double intensity){if(Vec.Check(intensity)<0||intensity>1)throw new ArgumentOutOfRangeException("intensity");lock(gate)ambient=intensity;}
        private Light GetLight(int slot){if(slot<0||slot>=lights.Length)throw new ArgumentOutOfRangeException("slot","Use slots 0 to 7.");return lights[slot];}
        public void SetLight(int slot,bool directional,double[] xyz,int rgb,double intensity) {
            Vec v=new Vec(xyz);rgb=Rgb(rgb);
            if(directional&&v.Length==0)throw new ArgumentException("Direction must be nonzero.");
            if(Vec.Check(intensity)<0||intensity>1)throw new ArgumentOutOfRangeException("intensity","Use 0 to 1.");
            lock(gate){var l=GetLight(slot);l.Directional=directional;l.Position=v;l.Color=rgb;l.Intensity=intensity;l.Enabled=true;}
        }
        public void EnableLight(int slot,bool enabled){lock(gate)GetLight(slot).Enabled=enabled;}
        public void ResetView(){lock(gate){target=new Vec();yaw=40;pitch=25;distance=12;viewExtent=5;}}
        public void SetupCamera(double[] eye,double[] lookAt) {
            Vec e=new Vec(eye),t=new Vec(lookAt),v=e-t;double d=v.Length;if(d<1e-12)throw new ArgumentException("Camera eye and target must differ.");
            lock(gate){target=t;distance=d;yaw=Math.Atan2(v.X,v.Z)*180/Math.PI;pitch=Math.Max(-89.9,Math.Min(89.9,Math.Asin(v.Y/d)*180/Math.PI));viewExtent=Math.Max(viewExtent,d/4);}
        }
        private void SceneBounds(SceneNode n,double[] parent,ref Vec min,ref Vec max,ref bool found) {
            if(!n.Visible)return;double[] world=Mat.Multiply(parent,n.Local());
            if(n.IncludeInFit && (n.Mesh!=null || (n.Batch!=null && n.Batch.Data.Length>0)))for(int i=0;i<8;i++){
                Vec a=n.Mesh!=null?n.Mesh.Min:n.Batch.Min,b=n.Mesh!=null?n.Mesh.Max:n.Batch.Max,p=Mat.Point(world,new Vec((i&1)==0?a.X:b.X,(i&2)==0?a.Y:b.Y,(i&4)==0?a.Z:b.Z));
                if(!found){min=max=p;found=true;}
                else{min=new Vec(Math.Min(min.X,p.X),Math.Min(min.Y,p.Y),Math.Min(min.Z,p.Z));max=new Vec(Math.Max(max.X,p.X),Math.Max(max.Y,p.Y),Math.Max(max.Z,p.Z));}
            }
            foreach(var child in n.Children)SceneBounds(child,world,ref min,ref max,ref found);
        }
        public void FitView() {
            lock(gate){Vec min=new Vec(),max=new Vec();bool found=false;SceneBounds(root,Mat.Identity(),ref min,ref max,ref found);
                if(!found){ResetView();return;}target=(min+max)*.5;viewExtent=Math.Max((max-min).Length*.5,1e-6);distance=viewExtent*3.3;}
        }
        protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);UpdateTimer();}
        protected override void OnHandleDestroyed(EventArgs e){if(timer!=null)timer.Stop();running=false;Release();base.OnHandleDestroyed(e);}
        protected override void OnVisibleChanged(EventArgs e){base.OnVisibleChanged(e);if(timer!=null)UpdateTimer();}
        private void UpdateTimer() {
            if(disposing||timer==null)return;
            if(requested&&IsHandleCreated&&Visible&&context==IntPtr.Zero){
                try{Initialize();lastError="";}catch(Exception ex){lastError=ex.Message;requested=false;Release();}
            }
            running=requested&&context!=IntPtr.Zero&&Visible;
            if(running){if(!timer.Enabled){previous=clock.Elapsed.TotalSeconds;timer.Start();}}
            else{timer.Stop();Interlocked.Exchange(ref fps,0);}
            if(IsHandleCreated)Invalidate();
        }
        private void Initialize(){
            surface=Handle;dc=Native.GetDC(surface);if(dc==IntPtr.Zero)throw new InvalidOperationException("Cannot obtain device context.");
            var p=new Native.PixelFormat{Size=(ushort)Marshal.SizeOf(typeof(Native.PixelFormat)),Version=1,Flags=0x25,ColorBits=32,DepthBits=24};
            if(Native.GetPixelFormat(dc)==0){int index=Native.ChoosePixelFormat(dc,ref p);if(index==0||!Native.SetPixelFormat(dc,index,ref p))throw new InvalidOperationException("Cannot set OpenGL pixel format.");}
            context=Native.wglCreateContext(dc);if(context==IntPtr.Zero)throw new InvalidOperationException("Cannot create OpenGL context.");
        }
        private void Release(){
            if(context!=IntPtr.Zero){if(Native.wglGetCurrentContext()==context)Native.wglMakeCurrent(IntPtr.Zero,IntPtr.Zero);Native.wglDeleteContext(context);context=IntPtr.Zero;}
            if(dc!=IntPtr.Zero&&surface!=IntPtr.Zero)Native.ReleaseDC(surface,dc);dc=surface=IntPtr.Zero;
        }
        private sealed class Context : IDisposable {
            private readonly IntPtr priorDc=Native.wglGetCurrentDC(),priorContext=Native.wglGetCurrentContext();
            public Context(IntPtr dc,IntPtr context){if(!Native.wglMakeCurrent(dc,context))throw new InvalidOperationException("Cannot activate OpenGL context.");}
            public void Dispose(){Native.wglMakeCurrent(priorDc,priorContext);}
        }
        protected override void OnPaintBackground(PaintEventArgs e){}
        protected override void OnPaint(PaintEventArgs e){
            if(ClientSize.Width<1||ClientSize.Height<1)return;
            try{
                if(context==IntPtr.Zero){int color;lock(gate)color=background;e.Graphics.Clear(Color.FromArgb(color|unchecked((int)0xFF000000)));return;}
                using(new Context(dc,context)){
                    lock(gate){
                        float[] bg=ColorValues(background,1);Native.glClearColor(bg[0],bg[1],bg[2],1);
                        Native.glViewport(0,0,ClientSize.Width,ClientSize.Height);
                        Native.glClear(Native.ColorBufferBit|Native.DepthBufferBit);
                        if(running)Render(ClientSize.Width,ClientSize.Height);
                    }
                    if(!Native.SwapBuffers(dc))throw new InvalidOperationException("OpenGL buffer swap failed.");
                }
                if(running){double now=clock.Elapsed.TotalSeconds,dt=now-previous;previous=now;if(dt>0&&dt<1){double old=FrameRate;Interlocked.Exchange(ref fps,old==0?1/dt:old*.9+.1/dt);}Interlocked.Increment(ref frames);}
            }catch(Exception ex){lastError=ex.Message;requested=false;Release();UpdateTimer();}
        }
        private static float[] ColorValues(int rgb,double intensity){return new[]{(float)(((rgb>>16)&255)/255.0*intensity),(float)(((rgb>>8)&255)/255.0*intensity),(float)((rgb&255)/255.0*intensity),1f};}
        private Vec Eye(){
            double y=yaw*Math.PI/180,p=pitch*Math.PI/180;
            return target+new Vec(Math.Sin(y)*Math.Cos(p),Math.Sin(p),Math.Cos(y)*Math.Cos(p))*distance;
        }
        private void Render(int width,int height){
            double aspect=(double)width/height,near=Math.Max(1e-9,distance/2000),far=Math.Max(distance+viewExtent*10,near*100),half=near*Math.Tan(Math.PI/8);
            Native.glEnable(Native.DepthTest);Native.glDepthFunc(Native.Lequal);Native.glEnable(0x0BA1); // normalize normals after scaling
            Native.glMatrixMode(Native.Projection);Native.glLoadIdentity();double x=half*Math.Max(1,aspect),y=half*Math.Max(1,1/aspect);Native.glFrustum(-x,x,-y,y,near,far);
            Native.glMatrixMode(Native.Modelview);Native.glLoadIdentity();Native.glMultMatrixd(Mat.View(Eye(),target));
            Native.glDisable(0x0B50);DrawGuides();
            Native.glEnable(0x0B50);Native.glLightModelfv(0x0B53,new[]{(float)ambient,(float)ambient,(float)ambient,1f});
            Native.glLightModelfv(0x0B52,new[]{1f}); // two sided
            for(int i=0;i<8;i++){
                uint id=(uint)(0x4000+i);Light light=lights[i];if(!light.Enabled){Native.glDisable(id);continue;}
                Native.glEnable(id);Vec p=light.Directional?light.Position.Unit():light.Position;
                Native.glLightfv(id,0x1203,new[]{(float)p.X,(float)p.Y,(float)p.Z,light.Directional?0f:1f});
                Native.glLightfv(id,0x1201,ColorValues(light.Color,light.Intensity));Native.glLightfv(id,0x1202,ColorValues(light.Color,light.Intensity*.3));
                Native.glLightfv(id,0x1200,new[]{0f,0f,0f,1f});
            }
            // Draw depth-writing opaque geometry first, then standard alpha and additive passes.
            DrawNode(root,Mat.Identity(),0);
            DrawNode(root,Mat.Identity(),1);
            DrawNode(root,Mat.Identity(),2);
            Native.glDepthMask(true);Native.glEnable(Native.DepthTest);Native.glDisable(Native.Blend);
            Native.glDisable(Native.PointSmooth);Native.glDisable(Native.LineSmooth);
            Native.glPointSize(1);Native.glLineWidth(1);
            Native.glDisable(0x0B50);
            uint error=Native.glGetError();if(error!=0)throw new InvalidOperationException("OpenGL error 0x"+error.ToString("X"));
        }
        private void DrawGuides() {
            double step=Math.Pow(10,Math.Floor(Math.Log10(Math.Max(viewExtent,1e-9))));
            if(grid){Native.glColor3f(.25f,.32f,.39f);Native.glBegin(Native.Lines);
                for(int i=-10;i<=10;i++){float a=(float)(i*step),b=(float)(10*step);Native.glVertex3f(a,0,-b);Native.glVertex3f(a,0,b);Native.glVertex3f(-b,0,a);Native.glVertex3f(b,0,a);}
                Native.glEnd();
            }
            if(axes){float l=(float)Math.Max(step,viewExtent*.35);Native.glLineWidth(2);Native.glBegin(Native.Lines);
                Native.glColor3f(.95f,.25f,.25f);Native.glVertex3f(0,0,0);Native.glVertex3f(l,0,0);
                Native.glColor3f(.25f,.9f,.4f);Native.glVertex3f(0,0,0);Native.glVertex3f(0,l,0);
                Native.glColor3f(.3f,.6f,1);Native.glVertex3f(0,0,0);Native.glVertex3f(0,0,l);
                Native.glEnd();Native.glLineWidth(1);
            }
        }
        private double[] BillboardMatrix(double[] world)
        {
            Vec center=Mat.Point(world,new Vec());
            Vec forward=(Eye()-target).Unit();
            Vec right=Vec.Cross(new Vec(0,1,0),forward).Unit();
            Vec up=Vec.Cross(forward,right).Unit();
            right=right*new Vec(world[0],world[1],world[2]).Length;
            up=up*new Vec(world[4],world[5],world[6]).Length;
            forward=forward*new Vec(world[8],world[9],world[10]).Length;
            return new[]{right.X,right.Y,right.Z,0,up.X,up.Y,up.Z,0,forward.X,forward.Y,forward.Z,0,center.X,center.Y,center.Z,1};
        }
        private static void ApplyStyle(SceneNode n)
        {
            if(n.DepthTest)Native.glEnable(Native.DepthTest);else Native.glDisable(Native.DepthTest);
            Native.glDepthMask(n.DepthWrite);
            if(n.BlendMode==0)Native.glDisable(Native.Blend);
            else
            {
                Native.glEnable(Native.Blend);
                Native.glBlendFunc(Native.SrcAlpha,n.BlendMode==2?Native.One:Native.OneMinusSrcAlpha);
            }
            if(n.Batch!=null)
            {
                Native.glDisable(0x0B50);
                if(n.BlendMode!=0){Native.glEnable(Native.PointSmooth);Native.glEnable(Native.LineSmooth);}
                else{Native.glDisable(Native.PointSmooth);Native.glDisable(Native.LineSmooth);}
                Native.glPointSize((float)n.PointLineSize);Native.glLineWidth((float)n.PointLineSize);
            }
            else if(n.Lit)Native.glEnable(0x0B50);else Native.glDisable(0x0B50);
        }
        private static void DrawBatch(VertexBatch batch)
        {
            if(batch.Data.Length==0)return;
            GCHandle pin=GCHandle.Alloc(batch.Data,GCHandleType.Pinned);
            try
            {
                IntPtr p=pin.AddrOfPinnedObject();
                Native.glEnableClientState(0x8074); // vertex array
                Native.glEnableClientState(0x8076); // color array
                Native.glVertexPointer(3,0x1406,28,p);
                Native.glColorPointer(4,0x1406,28,IntPtr.Add(p,12));
                Native.glDrawArrays((uint)batch.Primitive,0,batch.Data.Length/7);
            }
            finally
            {
                Native.glDisableClientState(0x8074);Native.glDisableClientState(0x8076);
                pin.Free();
            }
        }
        private static void DrawMesh(SceneNode n)
        {
            float[] color=ColorValues(n.Color,1);
            Native.glColor4f(color[0],color[1],color[2],1);
            Native.glMaterialfv(0x0408,0x1602,color);
            Native.glMaterialfv(0x0408,0x1202,new[]{.3f,.3f,.3f,1f});
            Native.glMaterialf(0x0408,0x1601,(float)n.Shine);
            Native.glPolygonMode(0x0408,n.Wireframe?0x1B01u:0x1B02u);
            GCHandle pin=GCHandle.Alloc(n.Mesh.Data,GCHandleType.Pinned);
            try
            {
                Native.glInterleavedArrays(0x2A25,0,pin.AddrOfPinnedObject());
                Native.glDrawArrays(4,0,n.Mesh.Data.Length/6);
            }
            finally
            {
                Native.glDisableClientState(0x8074);Native.glDisableClientState(0x8075);
                pin.Free();Native.glPolygonMode(0x0408,0x1B02);
            }
        }
        private void DrawNode(SceneNode n,double[] parent,int pass)
        {
            if(!n.Visible)return;
            double[] world=Mat.Multiply(parent,n.Local());
            if(n.BlendMode==pass && (n.Mesh!=null || n.Batch!=null))
            {
                ApplyStyle(n);
                Native.glPushMatrix();
                try
                {
                    Native.glMultMatrixd(n.Billboard?BillboardMatrix(world):world);
                    if(n.Mesh!=null)DrawMesh(n);
                    if(n.Batch!=null)DrawBatch(n.Batch);
                }
                finally{Native.glPopMatrix();}
            }
            foreach(var child in n.Children)DrawNode(child,world,pass);
        }
        protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);Focus();drag=e.Button;lastMouse=e.Location;Capture=true;}
        protected override void OnMouseMove(MouseEventArgs e){base.OnMouseMove(e);lock(gate){
            int dx=e.X-lastMouse.X,dy=e.Y-lastMouse.Y;lastMouse=e.Location;
            if(drag==MouseButtons.Left){yaw=(yaw+dx*.4)%360;pitch=Math.Max(-89.9,Math.Min(89.9,pitch+dy*.4));}
            if(drag==MouseButtons.Right||drag==MouseButtons.Middle){Vec f=(target-Eye()).Unit(),s=Vec.Cross(f,new Vec(0,1,0)).Unit(),u=Vec.Cross(s,f);target=target+s*(-dx*distance*.0015)+u*(dy*distance*.0015);}
        }}
        protected override void OnMouseUp(MouseEventArgs e){base.OnMouseUp(e);drag=MouseButtons.None;Capture=false;}
        protected override void OnMouseCaptureChanged(EventArgs e){base.OnMouseCaptureChanged(e);if(!Capture)drag=MouseButtons.None;}
        protected override void OnMouseWheel(MouseEventArgs e){base.OnMouseWheel(e);lock(gate)distance=Math.Max(1e-9,Math.Min(1e30,distance*Math.Pow(1.12,-e.Delta/120.0)));}
        protected override void OnKeyDown(KeyEventArgs e){base.OnKeyDown(e);if(e.KeyCode==Keys.F)FitView();if(e.KeyCode==Keys.R)ResetView();}
        protected override void Dispose(bool managed){disposing=true;requested=false;if(managed&&timer!=null){timer.Stop();timer.Dispose();}Release();base.Dispose(managed);}
    }
}

