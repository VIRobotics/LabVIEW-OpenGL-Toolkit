using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace LabVIEW.OpenGL
{
    internal sealed class SceneNode
    {
        public int Id, Parent;
        public string Name;
        public Mesh Mesh;
        public VertexBatch Batch;
        public bool Lit=true, Billboard=false, DepthTest=true, DepthWrite=true, IncludeInFit=true;
        public int BlendMode=0;
        public double PointLineSize=1;
        public int Color=0xB4C9E0;
        public double Shine=24;
        public bool Visible=true, Wireframe=false;
        public Vec Translation, Scale=new Vec(1,1,1);
        public double[] Rotation=Mat.Identity(), Imported=Mat.Identity();
        public readonly List<SceneNode> Children=new List<SceneNode>();
        public double[] Local() { return Mat.Multiply(Mat.Multiply(Mat.Multiply(Mat.Translation(Translation),Rotation),Mat.Scale(Scale)),Imported); }
    }
    internal static class Models
    {
        public static SceneNode Load(string filename) {
            if(String.IsNullOrWhiteSpace(filename))throw new ArgumentException("Model path is empty.");
            string ext=Path.GetExtension(filename).ToLowerInvariant();
            if(ext==".stl") return new SceneNode{Name=Path.GetFileNameWithoutExtension(filename),Mesh=Stl(filename)};
            if(ext==".wrl"||ext==".vrml") return new Wrl(File.ReadAllText(filename)).Read(Path.GetFileNameWithoutExtension(filename));
            throw new NotSupportedException("Use an STL or VRML (.wrl) file.");
        }
        private static Mesh Stl(string path) {
            var m=new MeshBuilder();
            using(var stream=File.OpenRead(path)) using(var reader=new BinaryReader(stream)) {
                if(stream.Length>=84) {
                    stream.Position=80; uint count=reader.ReadUInt32();
                    if(84L+50L*count==stream.Length) {
                        for(uint i=0;i<count;i++) {
                            stream.Position+=12;
                            Vec a=ReadVec(reader),b=ReadVec(reader),c=ReadVec(reader);
                            m.Triangle(a,b,c); reader.ReadUInt16();
                        }
                        return m.Build();
                    }
                }
            }
            var matches=Regex.Matches(File.ReadAllText(path),@"\bvertex\s+([^\s]+)\s+([^\s]+)\s+([^\s]+)",RegexOptions.IgnoreCase);
            if(matches.Count==0||matches.Count%3!=0)throw new InvalidDataException("Invalid ASCII or binary STL.");
            var v=new Vec[3]; int n=0;
            foreach(Match match in matches) {
                v[n++]=new Vec(Number(match.Groups[1].Value),Number(match.Groups[2].Value),Number(match.Groups[3].Value));
                if(n==3){m.Triangle(v[0],v[1],v[2]);n=0;}
            }
            return m.Build();
        }
        private static Vec ReadVec(BinaryReader r) {return new Vec(Vec.Check(r.ReadSingle()),Vec.Check(r.ReadSingle()),Vec.Check(r.ReadSingle()));}
        private static double Number(string s) {double x;if(!Double.TryParse(s,NumberStyles.Float,CultureInfo.InvariantCulture,out x))throw new InvalidDataException("Invalid number: "+s);return Vec.Check(x);}

        // VRML97 geometry subset. Parsing the node tree preserves DEF/USE and local transforms.
        private sealed class Wrl
        {
            private sealed class Node
            {
                public string Type,Name;
                public readonly Dictionary<string,object> Fields=new Dictionary<string,object>();
            }
            private readonly List<string> tokens=new List<string>();
            private readonly Dictionary<string,Node> definitions=new Dictionary<string,Node>();
            private int cursor;
            public Wrl(string text) {
                string header=text.TrimStart('\uFEFF',' ','\t','\r','\n');
                if(!header.StartsWith("#VRML V2.0",StringComparison.OrdinalIgnoreCase))
                    throw new NotSupportedException("VRML import expects VRML97 (#VRML V2.0 utf8).");
                foreach(Match match in Regex.Matches(text,"#[^\\r\\n]*|\"(?:\\\\.|[^\"\\\\])*\"|[{}\\[\\]]|[^\\s,{}\\[\\]\"#]+"))
                    if(match.Value[0]!='#')tokens.Add(match.Value);
            }
            private string Peek {get{return cursor<tokens.Count?tokens[cursor]:"";}}
            private string Take() {if(cursor>=tokens.Count)throw new InvalidDataException("Unexpected end of VRML.");return tokens[cursor++];}
            private void Expect(string s){if(Take()!=s)throw new InvalidDataException("Expected VRML token "+s);}
            private bool Accept(string s){if(Peek!=s)return false;cursor++;return true;}
            private double[] Numbers(int n){var v=new double[n];for(int i=0;i<n;i++)v[i]=Number(Take());return v;}
            private double[] NumberList() {
                if(!Accept("["))return Numbers(1);
                var values=new List<double>();while(!Accept("]"))values.Add(Number(Take()));return values.ToArray();
            }
            private List<Node> Nodes() {
                var list=new List<Node>();if(!Accept("[")){list.Add(Parse());return list;}
                while(!Accept("]"))list.Add(Parse());return list;
            }
            private Node Parse() {
                string name=null,type=Take();
                if(type=="NULL")return null;
                if(type=="USE") {string use=Take();Node existing;if(!definitions.TryGetValue(use,out existing))throw new InvalidDataException("Unknown USE "+use);return existing;}
                if(type=="DEF"){name=Take();type=Take();}
                var node=new Node{Type=type,Name=name};
                Expect("{");
                while(!Accept("}")) {
                    string field=Take();
                    if(field=="children"||field=="choice"||field=="level"){node.Fields[field]=Nodes();continue;}
                    if(field=="color"&&type=="Color"){node.Fields[field]=NumberList();continue;}
                    if(field=="geometry"||field=="appearance"||field=="material"||field=="coord"||field=="color"||field=="normal"||field=="texCoord"||field=="texture"||field=="textureTransform"){node.Fields[field]=Parse();continue;}
                    if(field=="translation"||field=="scale"||field=="center"||field=="size"||field=="diffuseColor"||field=="specularColor"||field=="emissiveColor"||field=="bboxCenter"||field=="bboxSize"){node.Fields[field]=Numbers(3);continue;}
                    if(field=="rotation"||field=="scaleOrientation"){node.Fields[field]=Numbers(4);continue;}
                    if(field=="point"||field=="coordIndex"||field=="colorIndex"||field=="normalIndex"||field=="texCoordIndex"||field=="vector"){node.Fields[field]=NumberList();continue;}
                    if(field=="radius"||field=="bottomRadius"||field=="height"||field=="shininess"||field=="whichChoice"||field=="transparency"){node.Fields[field]=Number(Take());continue;}
                    if(field=="ccw"||field=="convex"||field=="side"||field=="top"||field=="bottom"||field=="solid"){node.Fields[field]=Take()=="TRUE";continue;}
                    SkipValue();
                }
                if(name!=null)definitions[name]=node;
                return node;
            }
            private void SkipValue() {
                if(Accept("[")){int depth=1;while(depth>0){string t=Take();if(t=="[")depth++;if(t=="]")depth--;}return;}
                if(Peek=="DEF"||Peek=="USE"||(cursor+1<tokens.Count&&tokens[cursor+1]=="{")){Parse();return;}
                double number;if(Double.TryParse(Peek,NumberStyles.Float,CultureInfo.InvariantCulture,out number)){
                    do{Take();}while(Double.TryParse(Peek,NumberStyles.Float,CultureInfo.InvariantCulture,out number));return;
                }
                Take();
            }
            private static T Field<T>(Node n,string key,T fallback) {object v;if(n!=null&&n.Fields.TryGetValue(key,out v)&&v is T)return (T)v;return fallback;}
            private static Vec V(Node n,string key,Vec fallback){return new Vec(Field(n,key,fallback.Array()));}
            private static double[] R(Node n,string key,double factor){
                double[] a=Field(n,key,new double[]{0,1,0,0});return Mat.Rotation(new Vec(a[0],a[1],a[2]),a[3]*180/Math.PI*factor);
            }
            public SceneNode Read(string name) {
                var root=new SceneNode{Name=name};
                while(Peek!="") {
                    if(Accept("ROUTE")){Take();Expect("TO");Take();continue;}
                    SceneNode child=Convert(Parse(),0);if(child!=null)root.Children.Add(child);
                }
                if(!HasMesh(root))throw new NotSupportedException("VRML contains no supported renderable geometry.");
                return root;
            }
            private static bool HasMesh(SceneNode node) {if(node.Mesh!=null)return true;foreach(var c in node.Children)if(HasMesh(c))return true;return false;}
            private SceneNode Convert(Node n,int depth) {
                if(n==null)return null;if(depth>128)throw new InvalidDataException("VRML hierarchy is too deep.");
                var node=new SceneNode{Name=n.Name??n.Type};
                if(n.Type=="Shape") {
                    Node g=Field<Node>(n,"geometry",null);
                    if(g==null)return null;
                    switch(g.Type) {
                        case "Box":Vec size=V(g,"size",new Vec(2,2,2));node.Mesh=Shapes.Box(size.X,size.Y,size.Z);break;
                        case "Sphere":node.Mesh=Shapes.Sphere(Field(g,"radius",1.0),32);break;
                        case "Cylinder":node.Mesh=Shapes.Cylinder(Field(g,"radius",1.0),Field(g,"height",2.0),32,false,Field(g,"side",true),Field(g,"bottom",true),Field(g,"top",true));break;
                        case "Cone":node.Mesh=Shapes.Cylinder(Field(g,"bottomRadius",1.0),Field(g,"height",2.0),32,true,Field(g,"side",true),Field(g,"bottom",true));break;
                        case "IndexedFaceSet":node.Mesh=Faces(g);break;
                        default:throw new NotSupportedException("Unsupported VRML geometry: "+g.Type);
                    }
                    Node material=Field<Node>(Field<Node>(n,"appearance",null),"material",null);
                    Vec color=V(material,"diffuseColor",new Vec(.8,.8,.8));
                    node.Color=(Channel(color.X)<<16)|(Channel(color.Y)<<8)|Channel(color.Z);
                    node.Shine=128*Math.Max(0,Math.Min(1,Field(material,"shininess",.2)));
                    return node;
                }
                if(n.Type=="Transform"){
                    Vec t=V(n,"translation",new Vec()),c=V(n,"center",new Vec()),s=V(n,"scale",new Vec(1,1,1));
                    node.Imported=Mat.Multiply(Mat.Translation(t+c),Mat.Multiply(R(n,"rotation",1),Mat.Multiply(R(n,"scaleOrientation",1),Mat.Multiply(Mat.Scale(s),Mat.Multiply(R(n,"scaleOrientation",-1),Mat.Translation(c*-1))))));
                }
                var children=Field<List<Node>>(n,"children",null);
                if(n.Type=="Switch"){
                    var choices=Field<List<Node>>(n,"choice",new List<Node>());int i=(int)Field(n,"whichChoice",-1.0);
                    children=i>=0&&i<choices.Count?new List<Node>{choices[i]}:new List<Node>();
                }
                if(n.Type=="LOD"){var levels=Field<List<Node>>(n,"level",new List<Node>());children=levels.Count>0?new List<Node>{levels[0]}:levels;}
                if(children==null)return null;
                foreach(Node child in children){SceneNode c=Convert(child,depth+1);if(c!=null)node.Children.Add(c);}
                return node;
            }
            private static int Channel(double x){return (int)Math.Round(Math.Max(0,Math.Min(1,x))*255);}
            private static Mesh Faces(Node g) {
                double[] raw=Field(Field<Node>(g,"coord",null),"point",new double[0]),ids=Field(g,"coordIndex",new double[0]);
                if(raw.Length%3!=0)throw new InvalidDataException("VRML Coordinate.point must contain XYZ triples.");
                var vertices=new Vec[raw.Length/3];for(int i=0;i<vertices.Length;i++)vertices[i]=new Vec(raw[3*i],raw[3*i+1],raw[3*i+2]);
                var m=new MeshBuilder();var face=new List<Vec>();bool ccw=Field(g,"ccw",true);
                foreach(double id in ids){
                    if(id==-1){Triangulate(m,face,ccw);face.Clear();continue;}
                    if(id<0||id>=vertices.Length||id!=Math.Truncate(id))throw new InvalidDataException("VRML coordIndex out of range.");
                    face.Add(vertices[(int)id]);
                }
                Triangulate(m,face,ccw);return m.Build();
            }
            private static double Area(Vec a,Vec b,Vec c,int axis) {
                Vec cross=Vec.Cross(b-a,c-a);return axis==0?cross.X:axis==1?cross.Y:cross.Z;
            }
            private static void Triangulate(MeshBuilder m,List<Vec> face,bool ccw) {
                // Ear clipping also handles concave planar polygons.
                if(face.Count<3)return;
                var points=new List<Vec>();
                foreach(Vec p in face)if(points.Count==0||(p-points[points.Count-1]).Length>1e-15)points.Add(p);
                if(points.Count>1&&(points[0]-points[points.Count-1]).Length<=1e-15)points.RemoveAt(points.Count-1);
                if(points.Count<3)return;
                if(!ccw)points.Reverse();
                Vec normal=new Vec();for(int i=0;i<points.Count;i++)normal+=Vec.Cross(points[i],points[(i+1)%points.Count]);
                int axis=Math.Abs(normal.X)>Math.Abs(normal.Y)?0:1;if(Math.Abs(normal.Z)>Math.Abs(axis==0?normal.X:normal.Y))axis=2;
                double sign=Math.Sign(axis==0?normal.X:axis==1?normal.Y:normal.Z);if(sign==0)return;
                while(points.Count>3){
                    bool found=false;
                    for(int i=0;i<points.Count;i++){
                        int prev=(i+points.Count-1)%points.Count,next=(i+1)%points.Count;
                        Vec a=points[prev],b=points[i],c=points[next];double area=sign*Area(a,b,c,axis);
                        if(Math.Abs(area)<1e-20){points.RemoveAt(i);found=true;break;}
                        if(area<0)continue;
                        bool occupied=false;
                        for(int j=0;j<points.Count;j++)if(j!=prev&&j!=i&&j!=next){
                            Vec p=points[j];if(sign*Area(a,b,p,axis)>=0&&sign*Area(b,c,p,axis)>=0&&sign*Area(c,a,p,axis)>=0){occupied=true;break;}
                        }
                        if(occupied)continue;
                        m.Triangle(a,b,c);points.RemoveAt(i);found=true;break;
                    }
                    if(!found)throw new InvalidDataException("Cannot triangulate VRML polygon.");
                }
                if(points.Count==3)m.Triangle(points[0],points[1],points[2]);
            }
        }
    }
}

