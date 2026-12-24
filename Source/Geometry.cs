using System;
using System.Collections.Generic;

namespace LabVIEW.OpenGL
{
    internal struct Vec
    {
        public double X,Y,Z;
        public Vec(double x,double y,double z) { X=x; Y=y; Z=z; }
        public Vec(double[] v) {
            if (v==null || v.Length!=3) throw new ArgumentException("Expected three XYZ values.");
            X=Check(v[0]); Y=Check(v[1]); Z=Check(v[2]);
        }
        public static double Check(double x) {
            if (Double.IsNaN(x)||Double.IsInfinity(x)||Math.Abs(x)>1e30) throw new ArgumentException("Number must be finite and within +/-1e30.");
            return x;
        }
        public static double Positive(double x) { if(Check(x)<=0) throw new ArgumentException("Size must be positive."); return x; }
        public static Vec operator +(Vec a,Vec b) { return new Vec(a.X+b.X,a.Y+b.Y,a.Z+b.Z); }
        public static Vec operator -(Vec a,Vec b) { return new Vec(a.X-b.X,a.Y-b.Y,a.Z-b.Z); }
        public static Vec operator *(Vec a,double b) { return new Vec(a.X*b,a.Y*b,a.Z*b); }
        public double Length { get { return Math.Sqrt(X*X+Y*Y+Z*Z); } }
        public Vec Unit() { double l=Length; return l>1e-30 ? this*(1/l) : new Vec(0,1,0); }
        public static Vec Cross(Vec a,Vec b) { return new Vec(a.Y*b.Z-a.Z*b.Y,a.Z*b.X-a.X*b.Z,a.X*b.Y-a.Y*b.X); }
        public static double Dot(Vec a,Vec b) { return a.X*b.X+a.Y*b.Y+a.Z*b.Z; }
        public double[] Array() { return new[]{X,Y,Z}; }
    }

    internal static class Mat
    {
        public static double[] Identity() { return new double[]{1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1}; }
        public static double[] Multiply(double[] a,double[] b) {
            var m=new double[16];
            for(int c=0;c<4;c++) for(int r=0;r<4;r++) for(int k=0;k<4;k++) m[c*4+r]+=a[k*4+r]*b[c*4+k];
            return m;
        }
        public static double[] Translation(Vec v) { var m=Identity(); m[12]=v.X;m[13]=v.Y;m[14]=v.Z;return m; }
        public static double[] Scale(Vec v) { var m=Identity();m[0]=v.X;m[5]=v.Y;m[10]=v.Z;return m; }
        public static double[] Rotation(Vec axis,double degrees) {
            Vec.Check(degrees);
            if(axis.Length<1e-30) { if(degrees==0) return Identity(); throw new ArgumentException("Rotation axis must be nonzero."); }
            Vec a=axis.Unit(); double x=a.X,y=a.Y,z=a.Z,r=degrees*Math.PI/180,c=Math.Cos(r),s=Math.Sin(r),t=1-c;
            return new[]{t*x*x+c,t*x*y+s*z,t*x*z-s*y,0,t*x*y-s*z,t*y*y+c,t*y*z+s*x,0,t*x*z+s*y,t*y*z-s*x,t*z*z+c,0,0,0,0,1};
        }
        public static Vec Point(double[] m,Vec v) {
            return new Vec(m[0]*v.X+m[4]*v.Y+m[8]*v.Z+m[12],m[1]*v.X+m[5]*v.Y+m[9]*v.Z+m[13],m[2]*v.X+m[6]*v.Y+m[10]*v.Z+m[14]);
        }
        public static double[] View(Vec eye,Vec target) {
            Vec f=(target-eye).Unit(), s=Vec.Cross(f,new Vec(0,1,0)).Unit(), u=Vec.Cross(s,f);
            return new[]{s.X,u.X,-f.X,0,s.Y,u.Y,-f.Y,0,s.Z,u.Z,-f.Z,0,-Vec.Dot(s,eye),-Vec.Dot(u,eye),Vec.Dot(f,eye),1};
        }
    }

    internal sealed class Mesh
    {
        public readonly float[] Data;
        public readonly Vec Min,Max;
        public Mesh(List<float> data) {
            if(data.Count==0) throw new ArgumentException("Mesh contains no nondegenerate triangles.");
            Data=data.ToArray();
            Vec min=new Vec(Data[3],Data[4],Data[5]), max=min;
            for(int i=3;i<Data.Length;i+=6) {
                min=new Vec(Math.Min(min.X,Data[i]),Math.Min(min.Y,Data[i+1]),Math.Min(min.Z,Data[i+2]));
                max=new Vec(Math.Max(max.X,Data[i]),Math.Max(max.Y,Data[i+1]),Math.Max(max.Z,Data[i+2]));
            }
            Min=min;Max=max;
        }
    }
    internal sealed class MeshBuilder
    {
        private readonly List<float> data=new List<float>();
        private void Add(Vec p,Vec n) {
            data.Add((float)n.X);data.Add((float)n.Y);data.Add((float)n.Z);
            data.Add((float)Vec.Check(p.X));data.Add((float)Vec.Check(p.Y));data.Add((float)Vec.Check(p.Z));
        }
        public void Triangle(Vec a,Vec b,Vec c) {
            Vec n=Vec.Cross(b-a,c-a);
            if(n.Length<1e-30) return;
            n=n.Unit(); Add(a,n);Add(b,n);Add(c,n);
        }
        public void Smooth(Vec a,Vec b,Vec c,Vec na,Vec nb,Vec nc) {
            if(Vec.Cross(b-a,c-a).Length<1e-30) return;
            Add(a,na.Unit());Add(b,nb.Unit());Add(c,nc.Unit());
        }
        public void Quad(Vec a,Vec b,Vec c,Vec d) { Triangle(a,b,c);Triangle(a,c,d); }
        public Mesh Build() { return new Mesh(data); }
    }

    // Interleaved XYZ and RGBA. Immutable buffers can be safely swapped between LV and the render thread.
    internal sealed class VertexBatch
    {
        public readonly int Primitive;
        public readonly float[] Data;
        public readonly Vec Min,Max;

        public VertexBatch(int primitive,double[] vertices)
        {
            if(primitive<0 || primitive>6) throw new ArgumentOutOfRangeException("primitive");
            if(vertices==null || vertices.Length%7!=0)
                throw new ArgumentException("Vertices must be XYZRGBA tuples (7 doubles per vertex).");
            int count=vertices.Length/7;
            if((primitive==1 && count%2!=0)||(primitive==4 && count%3!=0))
                throw new ArgumentException("Incomplete line or triangle primitive.");
            Primitive=primitive;
            Data=new float[vertices.Length];
            Vec min=new Vec(),max=new Vec();
            for(int i=0;i<count;i++)
            {
                int k=i*7;
                Vec p=new Vec(Vec.Check(vertices[k]),Vec.Check(vertices[k+1]),Vec.Check(vertices[k+2]));
                if(i==0) min=max=p;
                else
                {
                    min=new Vec(Math.Min(min.X,p.X),Math.Min(min.Y,p.Y),Math.Min(min.Z,p.Z));
                    max=new Vec(Math.Max(max.X,p.X),Math.Max(max.Y,p.Y),Math.Max(max.Z,p.Z));
                }
                for(int j=0;j<7;j++)
                {
                    double v=Vec.Check(vertices[k+j]);
                    if(j>=3 && (v<0 || v>1)) throw new ArgumentException("RGBA values must be in [0,1].");
                    Data[k+j]=(float)v;
                }
            }
            Min=min; Max=max;
        }
    }

    internal static class Shapes
    {
        public static Mesh Box(double x,double y,double z) {
            x=Vec.Positive(x)/2;y=Vec.Positive(y)/2;z=Vec.Positive(z)/2;
            var a=new Vec(-x,-y,-z);var b=new Vec(x,-y,-z);var c=new Vec(x,y,-z);var d=new Vec(-x,y,-z);
            var e=new Vec(-x,-y,z);var f=new Vec(x,-y,z);var g=new Vec(x,y,z);var h=new Vec(-x,y,z);
            var m=new MeshBuilder();
            m.Quad(d,c,b,a);m.Quad(e,f,g,h);m.Quad(a,b,f,e);m.Quad(h,g,c,d);m.Quad(a,e,h,d);m.Quad(f,b,c,g);
            return m.Build();
        }
        private static int Segments(int n) { if(n<3||n>256) throw new ArgumentOutOfRangeException("segments","Use 3 to 256 segments."); return n; }
        private static Vec SpherePoint(double u,double v) { return new Vec(Math.Cos(v)*Math.Cos(u),Math.Sin(v),Math.Cos(v)*Math.Sin(u)); }
        public static Mesh Sphere(double radius,int segments) {
            Vec.Positive(radius); int n=Segments(segments), rings=Math.Max(3,n/2);
            var m=new MeshBuilder();
            for(int j=0;j<rings;j++) for(int i=0;i<n;i++) {
                double u=i*2*Math.PI/n, un=(i+1)*2*Math.PI/n, v=-Math.PI/2+j*Math.PI/rings,vn=-Math.PI/2+(j+1)*Math.PI/rings;
                Vec a=SpherePoint(u,v),b=SpherePoint(un,v),c=SpherePoint(un,vn),d=SpherePoint(u,vn);
                if(j>0) m.Smooth(a*radius,d*radius,b*radius,a,d,b);
                if(j<rings-1) m.Smooth(b*radius,d*radius,c*radius,b,d,c);
            }
            return m.Build();
        }
        public static Mesh Cylinder(double radius,double height,int segments,bool cone,bool side=true,bool bottomCap=true,bool topCap=true) {
            Vec.Positive(radius);Vec.Positive(height);int n=Segments(segments); double y=height/2; var m=new MeshBuilder();
            for(int i=0;i<n;i++) {
                double u=i*2*Math.PI/n,v=(i+1)*2*Math.PI/n;Vec a=new Vec(Math.Cos(u),0,Math.Sin(u)),b=new Vec(Math.Cos(v),0,Math.Sin(v));
                Vec lowA=a*radius+new Vec(0,-y,0),lowB=b*radius+new Vec(0,-y,0),topA=cone?new Vec(0,y,0):a*radius+new Vec(0,y,0),topB=cone?topA:b*radius+new Vec(0,y,0);
                Vec na=new Vec(a.X,cone?radius/height:0,a.Z),nb=new Vec(b.X,cone?radius/height:0,b.Z);
                if(side) {
                    m.Smooth(lowA,topA,lowB,na,cone?(na+nb).Unit():na,nb);
                    if(!cone) m.Smooth(lowB,topA,topB,nb,na,nb);
                }
                if(bottomCap) m.Triangle(new Vec(0,-y,0),lowA,lowB);
                if(!cone&&topCap) m.Triangle(new Vec(0,y,0),topB,topA);
            }
            return m.Build();
        }
        public static Mesh Torus(double major,double minor,int segments) {
            Vec.Positive(major);Vec.Positive(minor);if(minor>=major)throw new ArgumentException("Minor radius must be smaller than major radius.");
            int n=Segments(segments), k=Math.Max(6,n/2); var m=new MeshBuilder();
            for(int i=0;i<n;i++) for(int j=0;j<k;j++) {
                double u=i*2*Math.PI/n,un=(i+1)*2*Math.PI/n,v=j*2*Math.PI/k,vn=(j+1)*2*Math.PI/k;
                Vec a=RingNormal(u,v),b=RingNormal(un,v),c=RingNormal(un,vn),d=RingNormal(u,vn);
                Vec p=RingPoint(u,v,major,minor),q=RingPoint(un,v,major,minor),r=RingPoint(un,vn,major,minor),s=RingPoint(u,vn,major,minor);
                m.Smooth(p,s,q,a,d,b);m.Smooth(q,s,r,b,d,c);
            }
            return m.Build();
        }
        private static Vec RingNormal(double u,double v) {return new Vec(Math.Cos(v)*Math.Cos(u),Math.Sin(v),Math.Cos(v)*Math.Sin(u));}
        private static Vec RingPoint(double u,double v,double major,double minor) {return new Vec(Math.Cos(u)*major,0,Math.Sin(u)*major)+RingNormal(u,v)*minor;}
        public static Mesh Indexed(double[] xyz,int[] indices) {
            if(xyz==null||xyz.Length%3!=0||indices==null||indices.Length%3!=0)throw new ArgumentException("Vertices and triangle indices must be XYZ / index triples.");
            var points=new Vec[xyz.Length/3];for(int i=0;i<points.Length;i++)points[i]=new Vec(new[]{xyz[3*i],xyz[3*i+1],xyz[3*i+2]});
            var m=new MeshBuilder();
            for(int i=0;i<indices.Length;i+=3) {
                for(int j=0;j<3;j++)if(indices[i+j]<0||indices[i+j]>=points.Length)throw new ArgumentException("Triangle index out of range.");
                m.Triangle(points[indices[i]],points[indices[i+1]],points[indices[i+2]]);
            }
            return m.Build();
        }
    }
}
