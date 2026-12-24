using System;
using System.Runtime.InteropServices;

namespace LabVIEW.OpenGL
{
    internal static class Native
    {
        internal const uint ColorBufferBit=0x4000, DepthBufferBit=0x0100, Points=0,
            Lines=1, LineStrip=3, TriangleFan=6, Quads=7, QuadStrip=8,
            DepthTest=0x0B71, Blend=0x0BE2, LineSmooth=0x0B20, PointSmooth=0x0B10,
            LineSmoothHint=0x0C52, PointSmoothHint=0x0C51, Nicest=0x1102,
            SrcAlpha=0x0302, OneMinusSrcAlpha=0x0303, One=1, Lequal=0x0203,
            Projection=0x1701, Modelview=0x1700, UnsignedByte=0x1401;

        [StructLayout(LayoutKind.Sequential)]
        internal struct PixelFormat
        {
            public ushort Size,Version;
            public uint Flags;
            public byte PixelType,ColorBits,RedBits,RedShift,GreenBits,GreenShift,BlueBits,BlueShift,
                AlphaBits,AlphaShift,AccumBits,AccumRedBits,AccumGreenBits,AccumBlueBits,AccumAlphaBits,
                DepthBits,StencilBits,AuxBuffers,LayerType,Reserved;
            public uint LayerMask,VisibleMask,DamageMask;
        }

        // HWND, HDC, HGLRC and GDI handles are pointer-sized in both x86 and x64.
        [DllImport("user32.dll", ExactSpelling=true)]
        internal static extern IntPtr GetDC(IntPtr hwnd);
        [DllImport("user32.dll", ExactSpelling=true)]
        internal static extern int ReleaseDC(IntPtr hwnd,IntPtr dc);
        [DllImport("gdi32.dll", ExactSpelling=true)]
        internal static extern int GetPixelFormat(IntPtr dc);
        [DllImport("gdi32.dll", ExactSpelling=true)]
        internal static extern int ChoosePixelFormat(IntPtr dc,ref PixelFormat format);
        [DllImport("gdi32.dll", ExactSpelling=true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool SetPixelFormat(IntPtr dc,int index,ref PixelFormat format);
        [DllImport("gdi32.dll", ExactSpelling=true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool SwapBuffers(IntPtr dc);
        [DllImport("gdi32.dll", ExactSpelling=true,CharSet=CharSet.Unicode)]
        internal static extern IntPtr CreateFontW(int height,int width,int escapement,int orientation,int weight,
            uint italic,uint underline,uint strikeout,uint charset,uint outputPrecision,uint clipPrecision,
            uint quality,uint pitchAndFamily,string face);
        [DllImport("gdi32.dll", ExactSpelling=true)]
        internal static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
        [DllImport("gdi32.dll", ExactSpelling=true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool DeleteObject(IntPtr obj);

        [DllImport("opengl32.dll", ExactSpelling=true)]
        internal static extern IntPtr wglCreateContext(IntPtr dc);
        [DllImport("opengl32.dll", ExactSpelling=true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool wglMakeCurrent(IntPtr dc,IntPtr context);
        [DllImport("opengl32.dll", ExactSpelling=true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool wglDeleteContext(IntPtr context);
        [DllImport("opengl32.dll", ExactSpelling=true)]
        internal static extern IntPtr wglGetCurrentContext();
        [DllImport("opengl32.dll", ExactSpelling=true)]
        internal static extern IntPtr wglGetCurrentDC();
        [DllImport("opengl32.dll", ExactSpelling=true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool wglUseFontBitmapsW(IntPtr dc,uint first,uint count,uint listBase);

        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glViewport(int x,int y,int width,int height);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glClearColor(float r,float g,float b,float a);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glClear(uint mask);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glEnable(uint capability);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glDisable(uint capability);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glHint(uint target,uint mode);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glDepthFunc(uint function);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glDepthMask([MarshalAs(UnmanagedType.I1)] bool flag);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glBlendFunc(uint source,uint destination);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glMatrixMode(uint mode);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glLoadIdentity();
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glOrtho(double left,double right,double bottom,double top,double near,double far);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glFrustum(double left,double right,double bottom,double top,double near,double far);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glTranslatef(float x,float y,float z);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glRotatef(float angle,float x,float y,float z);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glPushMatrix();
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glPopMatrix();
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glColor3f(float r,float g,float b);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glColor4f(float r,float g,float b,float a);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glVertex2f(float x,float y);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glVertex3f(float x,float y,float z);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glBegin(uint mode);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glEnd();
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glPointSize(float size);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glLineWidth(float width);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern uint glGenLists(int range);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glDeleteLists(uint list,int range);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glListBase(uint list);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glRasterPos2f(float x,float y);
        [DllImport("opengl32.dll", ExactSpelling=true)] internal static extern void glCallLists(int count,uint type,byte[] lists);
        [DllImport("opengl32.dll")] internal static extern void glMultMatrixd(double[] m);
        [DllImport("opengl32.dll")] internal static extern void glNormal3f(float x,float y,float z);
        [DllImport("opengl32.dll")] internal static extern void glLightfv(uint light,uint parameter,float[] values);
        [DllImport("opengl32.dll")] internal static extern void glLightf(uint light,uint parameter,float value);
        [DllImport("opengl32.dll")] internal static extern void glLightModelfv(uint parameter,float[] values);
        [DllImport("opengl32.dll")] internal static extern void glMaterialfv(uint face,uint parameter,float[] values);
        [DllImport("opengl32.dll")] internal static extern void glMaterialf(uint face,uint parameter,float value);
        [DllImport("opengl32.dll")] internal static extern void glInterleavedArrays(uint format,int stride,IntPtr pointer);
        [DllImport("opengl32.dll")] internal static extern void glDrawArrays(uint mode,int first,int count);
        [DllImport("opengl32.dll")] internal static extern void glDisableClientState(uint array);
        [DllImport("opengl32.dll")] internal static extern void glPolygonMode(uint face,uint mode);
        [DllImport("opengl32.dll")] internal static extern uint glGetError();
        [DllImport("opengl32.dll")] internal static extern void glEnableClientState(uint array);
        [DllImport("opengl32.dll")] internal static extern void glVertexPointer(int size,uint type,int stride,IntPtr pointer);
        [DllImport("opengl32.dll")] internal static extern void glColorPointer(int size,uint type,int stride,IntPtr pointer);
    }
}


