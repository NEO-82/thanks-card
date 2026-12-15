using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Xml;
using System.Linq;
using System.Collections.Generic;

class Design {
    public string Name, Frame, Title, Deco;
    public Color Paper, Ink, Accent;
    public Rectangle Photo;
    public int[] Head, Body, Sign;
    public int Date;
    public bool Sans, Left;
    public Bitmap Background;
    static int[] Numbers(string s){ return Array.ConvertAll(s.Split(' '),int.Parse); }
    public Design(XmlElement e){
        Name=e.GetAttribute("name"); Title=e.GetAttribute("title");
        Frame=e.GetAttribute("frame"); Deco=e.GetAttribute("ornament");
        Paper=ColorTranslator.FromHtml("#"+e.GetAttribute("paper"));
        Ink=ColorTranslator.FromHtml("#"+e.GetAttribute("ink"));
        Accent=ColorTranslator.FromHtml("#"+e.GetAttribute("accent"));
        var r=Numbers(e.GetAttribute("photo"));
        Photo=new Rectangle(r[0],r[1],r[2],r[3]);
        Head=Numbers(e.GetAttribute("head")); Body=Numbers(e.GetAttribute("body"));
        Sign=Numbers(e.GetAttribute("sign")); Date=int.Parse(e.GetAttribute("date"));
        Sans=e.GetAttribute("font")=="sans"; Left=e.GetAttribute("align")=="left";
        if(e.HasAttribute("background")) Background=new Bitmap(e.GetAttribute("background"));
    }
}
class Card {
    public const string Default="저희 두 사람의 새로운 시작을\r\n축복해 주셔서 진심으로 감사드립니다.\r\n\r\n보내주신 따뜻한 마음을 잊지 않고\r\n서로 아끼며 행복하게 살아가겠습니다.";
    public string Groom="", Bride="", Date="", Message=Default;
    public Bitmap Photo;
    public Design D;
    public float Zoom=1, X,Y;
    static PrivateFontCollection fonts=new PrivateFontCollection();
    public static bool Windows=Environment.OSVersion.Platform==PlatformID.Win32NT;
    static FontFamily serif,sans;
    public static void Init(){
        if(Windows){
            fonts.AddFontFile(Path.GetFullPath("fonts/NanumGothic.ttf"));
            fonts.AddFontFile(Path.GetFullPath("fonts/NanumMyeongjo.ttf"));
            var f=fonts.Families;
            sans=f.First(a=>a.GetName(1033).IndexOf("Gothic",StringComparison.OrdinalIgnoreCase)>=0);
            serif=f.First(a=>a.Name!=sans.Name);
        } else {
            serif=new FontFamily("NanumMyeongjo"); sans=new FontFamily("NanumGothic");
        }
    }
    public void Reset(){ Zoom=1; X=Y=0; }
    public void Move(float dx,float dy,float factor){
        if(Photo==null)return;
        float old=Zoom;
        Zoom=Math.Max(1,Math.Min(5,Zoom*factor));
        var r=D.Photo;
        float scale=Zoom*Math.Max((float)r.Width/Photo.Width,(float)r.Height/Photo.Height);
        float w=Math.Max(0,(Photo.Width*scale-r.Width)/2), h=Math.Max(0,(Photo.Height*scale-r.Height)/2);
        X=Math.Max(-w,Math.Min(w,X*Zoom/old+dx));
        Y=Math.Max(-h,Math.Min(h,Y*Zoom/old+dy));
    }
    // Some GDI+ implementations omit APP1 properties on stream loads.
    static int JpegOrientation(Stream stream){
        try{
            stream.Position=0;
            if(stream.ReadByte()!=255||stream.ReadByte()!=216)return 1;
            while(stream.ReadByte()==255){
                int marker=stream.ReadByte();
                while(marker==255)marker=stream.ReadByte();
                if(marker<0||marker==218||marker==217)return 1;
                int size=stream.ReadByte()*256+stream.ReadByte()-2;
                if(size<0)return 1;
                if(marker!=225||size<20){stream.Seek(size,SeekOrigin.Current);continue;}
                var data=new byte[size];
                if(stream.Read(data,0,size)!=size)return 1;
                if(System.Text.Encoding.ASCII.GetString(data,0,6)!="Exif\0\0")continue;
                bool le=data[6]==73;
                Func<int,int> word=i=>le?data[i]+256*data[i+1]:256*data[i]+data[i+1];
                if(word(8)!=42||word(le?12:10)!=0)return 1;
                int dir=6+word(le?10:12);
                if(dir+2>size)return 1;
                int n=word(dir);
                for(int i=dir+2;n-->0&&i+12<=size;i+=12)
                    if(word(i)==274&&word(i+2)==3)return word(i+8);
            }
            return 1;
        }finally{stream.Position=0;}
    }
    public static Bitmap Read(string path){
        using(var stream=File.OpenRead(path)){
        int orientation=JpegOrientation(stream);
        using(var src=Image.FromStream(stream,true,true)){
            if(src.RawFormat.Guid!=ImageFormat.Jpeg.Guid && src.RawFormat.Guid!=ImageFormat.Png.Guid)
                throw new InvalidDataException();
            if((long)src.Width*src.Height>120000000)throw new InvalidDataException();
            if(orientation==1&&src.PropertyIdList.Contains(274)){
                byte[] v=src.GetPropertyItem(274).Value;
                if(v.Length>=2)orientation=Math.Max(v[0],v[1]);
            }
            float k=Math.Min(1,4800f/Math.Max(src.Width,src.Height));
            var b=new Bitmap(Math.Max(1,(int)(src.Width*k)),Math.Max(1,(int)(src.Height*k)));
            try {
                using(var g=Graphics.FromImage(b)){
                    g.InterpolationMode=InterpolationMode.HighQualityBicubic;
                    g.DrawImage(src,new Rectangle(0,0,b.Width,b.Height));
                }
                if(orientation>=2 && orientation<=8)
                    b.RotateFlip((RotateFlipType)new int[]{0,0,4,2,6,5,1,7,3}[orientation]);
                return b;
            }catch{b.Dispose();throw;}
        }
        }
    }
    GraphicsPath Outline(){
        var p=new GraphicsPath(); var r=D.Photo;
        int x=r.X,y=r.Y,w=r.Width,h=r.Height;
        if(D.Frame=="oval")p.AddEllipse(r);
        else if(D.Frame=="arch"){
            p.AddArc(x,y,w,w,180,180); p.AddLine(x+w,y+h,x,y+h);
        }else if(D.Frame=="round"){
            int a=160;
            p.AddArc(x,y,a,a,180,90);p.AddArc(x+w-a,y,a,a,270,90);
            p.AddArc(x+w-a,y+h-a,a,a,0,90);p.AddArc(x,y+h-a,a,a,90,90);
        }else p.AddRectangle(r);
        p.CloseFigure();return p;
    }
    void Decorate(Graphics g){
        var r=D.Photo;
        using(var pen=new Pen(D.Accent,3))
        using(var brush=new SolidBrush(D.Accent)){
            switch(D.Deco){
            case "double":
                g.DrawRectangle(pen,44,44,992,1832);g.DrawRectangle(pen,56,56,968,1808);break;
            case "diamond":
                g.FillPolygon(brush,new[]{new Point(540,52),new Point(550,69),new Point(540,86),new Point(530,69)});break;
            case "bar":g.FillRectangle(brush,90,64,112,10);break;
            case "heart":
                using(var heart=new GraphicsPath()){
                    heart.AddBezier(540,103,466,52,533,34,540,65);
                    heart.AddBezier(540,65,547,34,614,52,540,103);g.FillPath(brush,heart);
                }break;
            case "corners":
                g.DrawLine(pen,68,80,68,223);g.DrawLine(pen,1012,80,1012,223);break;
            case "issue":
                g.DrawLine(pen,78,270,1002,270);g.DrawLine(pen,78,1558,1002,1558);break;
            case "film":
                g.FillRectangle(Brushes.Black,r.X-54,r.Y-24,r.Width+108,r.Height+48);
                using(var hole=new SolidBrush(D.Paper))
                    for(int y=r.Y;y<r.Bottom-24;y+=48)
                        foreach(int x in new[]{r.X-38,r.Right+14})g.FillRectangle(hole,x,y,24,19);
                break;
            case "flowers":case "leaf":
                foreach(int side in new[]{0,1}){
                    var state=g.Save();
                    g.TranslateTransform(side==0?r.Left:r.Right,side==0?r.Bottom:r.Top);
                    g.RotateTransform(side*180+24);
                    g.DrawBezier(pen,0,0,-86,-55,-60,-170,-110,-223);
                    for(int i=0;i<5;i++){
                        g.FillEllipse(brush,-72-i*9,-66-i*33,17,38);
                        g.FillEllipse(brush,-48-i*9,-86-i*33,23,29);
                    }
                    if(D.Deco=="flowers"){
                        g.TranslateTransform(-76,-191);
                        using(var petal=new SolidBrush(Color.FromArgb(230,175,163)))
                            for(int i=0;i<6;i++){g.RotateTransform(60);g.FillEllipse(petal,-17,-53,34,58);}
                        g.FillEllipse(brush,-11,-11,22,22);
                    }
                    g.Restore(state);
                }break;
            }
        }
    }
    // Layout is cached per text block. Never measure at thumbnail or screen scale.
    class Layout {
        public string Value;
        public string[] Lines;
        public Design Design;
        public int Size;
    }
    Dictionary<int,Layout> layouts=new Dictionary<int,Layout>();
    Layout FitText(string value,int size,int height,FontFamily family,StringFormat fmt){
        using(var surface=new Bitmap(1,1))
        using(var measure=Graphics.FromImage(surface)){
            measure.TextRenderingHint=TextRenderingHint.AntiAlias;
            var lines=value.Replace("\r","").Split('\n');
            if(height==345){
                var wrapped=new List<string>();
                using(var normal=new Font(family,size,FontStyle.Regular,GraphicsUnit.Pixel)){
                    foreach(string line in lines){
                        string row="";
                        var chars=System.Globalization.StringInfo.GetTextElementEnumerator(line);
                        while(chars.MoveNext()){
                            string c=chars.GetTextElement();
                            if(measure.MeasureString(row+c,normal,2000,fmt).Width>896){
                                wrapped.Add(row);row="";
                            }
                            row+=c;
                        }
                        wrapped.Add(row);
                    }
                }
                lines=wrapped.ToArray();
            }
            int s=size;
            for(;s>1;s--){
                if(lines.Length>1&&s*1.52f*lines.Length>height)continue;
                using(var font=new Font(family,s,FontStyle.Regular,GraphicsUnit.Pixel))
                    if(lines.All(l=>measure.MeasureString(l,font,30000,fmt).Width<=896))break;
            }
            return new Layout{Value=value,Lines=lines,Size=s,Design=D};
        }
    }
    public void ClearLayouts(){layouts.Clear();}
    void Text(Graphics g,string value,int y,int size,int height,Color color,bool center=false){
        if(string.IsNullOrWhiteSpace(value))return;
        var family=D.Sans?sans:serif;
        using(var fmt=new StringFormat(StringFormat.GenericTypographic))
        using(var b=new SolidBrush(color)){
            fmt.Alignment=D.Left&&!center?StringAlignment.Near:StringAlignment.Center;
            fmt.LineAlignment=StringAlignment.Center;
            fmt.FormatFlags|=StringFormatFlags.NoWrap;
            Layout layout;
            if(!layouts.TryGetValue(y,out layout)||layout.Design!=D||layout.Value!=value)
                layouts[y]=layout=FitText(value,size,height,family,fmt);
            using(var font=new Font(family,layout.Size,FontStyle.Regular,GraphicsUnit.Pixel)){
                float step=layout.Size*1.52f;
                for(int i=0;i<layout.Lines.Length;i++)
                    g.DrawString(layout.Lines[i],font,b,new PointF(D.Left&&!center?92:540,
                        y+(i-(layout.Lines.Length-1)/2f)*step),fmt);
            }
        }
    }
    public void Draw(Graphics g,int width){
        var initial=g.Save();
        try {
            g.ScaleTransform(width/1080f,width/1080f);
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.TextRenderingHint=TextRenderingHint.AntiAlias;
            g.InterpolationMode=width>=1080?InterpolationMode.HighQualityBicubic:InterpolationMode.Bilinear;
            using(var bg=new SolidBrush(D.Paper))g.FillRectangle(bg,0,0,1080,1920);
            if(D.Background!=null)g.DrawImage(D.Background,0,0,1080,1920);
            Decorate(g);
            var r=D.Photo;
            using(var path=Outline()){
                var state=g.Save();g.SetClip(path);
                if(Photo!=null){
                    float k=Zoom*Math.Max((float)r.Width/Photo.Width,(float)r.Height/Photo.Height);
                    float w=k*Photo.Width,h=k*Photo.Height;
                    g.DrawImage(Photo,r.X+(r.Width-w)/2+X,r.Y+(r.Height-h)/2+Y,w,h);
                }else{
                    using(var fill=new LinearGradientBrush(r,Color.FromArgb(225,216,202),Color.FromArgb(178,163,142),60f))
                        g.FillRectangle(fill,r);
                    int mid=r.Y+r.Height/2;
                    using(var pen=new Pen(Color.White,4)){
                        g.DrawEllipse(pen,481,mid-86,77,77);g.DrawEllipse(pen,522,mid-86,77,77);
                    }
                    Text(g,"사진을 불러오세요",mid+64,39,80,Color.White,true);
                }
                g.Restore(state);
                if(D.Frame=="line"||D.Frame=="arch"||D.Frame=="oval")
                    using(var pen=new Pen(D.Accent,5))g.DrawPath(pen,path);
            }
            Text(g,D.Title,D.Head[0],D.Head[1],240,D.Accent);
            Text(g,Message,D.Body[0],D.Body[1],345,D.Ink);
            Text(g,"신랑 "+Groom+"  ·  신부 "+Bride,D.Sign[0],D.Sign[1],90,D.Ink);
            Text(g,Date,D.Date,34,60,D.Accent);
        } finally {g.Restore(initial);}
    }
    // LittleCMS built-in sRGB profile, generated with Pillow ImageCms.
    static readonly byte[] profile=Convert.FromBase64String("AAACTGxjbXMEQAAAbW50clJHQiBYWVogB+oADAAPAAcAIwAQYWNzcEFQUEwAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAPbWAAEAAAAA0y1sY21zAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAALZGVzYwAAAQgAAAA2Y3BydAAAAUAAAABMd3RwdAAAAYwAAAAUY2hhZAAAAaAAAAAsclhZWgAAAcwAAAAUYlhZWgAAAeAAAAAUZ1hZWgAAAfQAAAAUclRSQwAAAggAAAAgZ1RSQwAAAggAAAAgYlRSQwAAAggAAAAgY2hybQAAAigAAAAkbWx1YwAAAAAAAAABAAAADGVuVVMAAAAaAAAAHABzAFIARwBCACAAYgB1AGkAbAB0AC0AaQBuAABtbHVjAAAAAAAAAAEAAAAMZW5VUwAAADAAAAAcAE4AbwAgAGMAbwBwAHkAcgBpAGcAaAB0ACwAIAB1AHMAZQAgAGYAcgBlAGUAbAB5WFlaIAAAAAAAAPbWAAEAAAAA0y1zZjMyAAAAAAABDEIAAAXe///zJQAAB5MAAP2Q///7of///aIAAAPcAADAblhZWiAAAAAAAABvoAAAOPUAAAOQWFlaIAAAAAAAACSfAAAPhAAAtsNYWVogAAAAAAAAYpcAALeHAAAY2XBhcmEAAAAAAAMAAAACZmYAAPKnAAANWQAAE9AAAApbY2hybQAAAAAAAwAAAACj1wAAVHsAAEzNAACZmgAAJmYAAA9c");
    static void WriteColorTagged(Bitmap b,string path,bool jpg){
        using(var raw=new MemoryStream()){
            if(jpg){
                using(var ep=new EncoderParameters(1)){
                    ep.Param[0]=new EncoderParameter(Encoder.Quality,90L);
                    b.Save(raw,ImageCodecInfo.GetImageEncoders().First(c=>c.MimeType=="image/jpeg"),ep);
                }
            }else b.Save(raw,ImageFormat.Png);
            using(var dst=new FileStream(path,FileMode.CreateNew)){
                int pos=jpg?2:33;
                var data=raw.GetBuffer();
                dst.Write(data,0,pos);
                if(jpg){
                    int len=profile.Length+16;
                    byte[] header={255,226,(byte)(len>>8),(byte)len,73,67,67,95,80,82,79,70,73,76,69,0,1,1};
                    dst.Write(header,0,header.Length);
                    dst.Write(profile,0,profile.Length);
                }else{
                    // Insert sRGB intent 0 just after IHDR unless encoder already tagged it.
                    byte[] chunk={0,0,0,1,115,82,71,66,0,174,206,28,233};
                    bool tagged=false;
                    for(int j=pos;j+12<=raw.Length;){
                        string name=System.Text.Encoding.ASCII.GetString(data,j+4,4);
                        if(name=="IDAT")break;
                        if(name=="sRGB"||name=="iCCP")tagged=true;
                        j+=12+(data[j]<<24)+(data[j+1]<<16)+(data[j+2]<<8)+data[j+3];
                    }
                    if(!tagged)dst.Write(chunk,0,chunk.Length);
                }
                dst.Write(data,pos,(int)raw.Length-pos);
            }
        }
    }
    public void Export(string path,bool jpg,bool replace){
        string tmp=Path.Combine(Path.GetDirectoryName(path),Guid.NewGuid()+".tmp");
        try{
            using(var b=new Bitmap(1080,1920,PixelFormat.Format24bppRgb)){
                using(var g=Graphics.FromImage(b))Draw(g,1080);
                WriteColorTagged(b,tmp,jpg);
            }
            if(replace)File.Replace(tmp,path,null);else File.Move(tmp,path);
        }finally{if(File.Exists(tmp))File.Delete(tmp);}
    }
}
