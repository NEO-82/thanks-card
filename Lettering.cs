using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Globalization;
using System.Runtime.InteropServices;

public class LetterStyle {
    public string Face;
    public int Size,Argb,Tracking,Leading=145;
    public bool Bold;
    public LetterStyle(){}
    public LetterStyle(string face,int size,Color color){Face=face;Size=size;Argb=color.ToArgb();}
    public LetterStyle Copy(){return (LetterStyle)MemberwiseClone();}
    internal static LetterStyle[] Defaults(Design d){
        return new[]{new LetterStyle(d.Faces[0],d.Head[1],d.Accent),
            new LetterStyle(d.Faces[1],d.Sign[1],d.Ink),
            new LetterStyle(d.Faces[1],34,d.Accent),
            new LetterStyle(d.Faces[1],d.Body[1],d.Ink)};
    }
}
static class Typefaces {
    public static readonly string[] Bundled={"Gowun Batang","Gowun Dodum","NanumGothic","NanumMyeongjo","Nanum Pen","Allura","Great Vibes","Limelight","Marcellus","Prata"};
    static PrivateFontCollection embedded=new PrivateFontCollection();
    static Dictionary<string,FontFamily> faces=new Dictionary<string,FontFamily>();
    static Dictionary<string,bool> hangul=new Dictionary<string,bool>();
    public static string[] Installed;
    public static void Load(){
        if(Card.Windows)foreach(string p in Directory.GetFiles("fonts","*.ttf"))embedded.AddFontFile(Path.GetFullPath(p));
        var loaded=embedded.Families;
        foreach(string key in Bundled){
            faces[key]=Card.Windows?loaded.First(f=>f.GetName(1033)==key):new FontFamily(key);
            hangul[key]=Array.IndexOf(Bundled,key)<5;
        }
        foreach(var f in FontFamily.Families){
            if(f.IsStyleAvailable(FontStyle.Regular)&&!f.Name.StartsWith("@"))faces["PC · "+f.Name]=f;
            else f.Dispose();
        }
        Installed=faces.Keys.Where(k=>k.StartsWith("PC · ")).OrderBy(k=>k).ToArray();
    }
    [DllImport("gdi32.dll")]static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
    [DllImport("gdi32.dll")]static extern bool DeleteObject(IntPtr obj);
    [DllImport("gdi32.dll",CharSet=CharSet.Unicode)]static extern uint GetGlyphIndicesW(IntPtr dc,string text,int length,ushort[] indices,uint flags);
    public static bool Has(string key){return key!=null&&faces.ContainsKey(key);}
    public static FontFamily Family(string key){return faces[Has(key)?key:"Gowun Batang"];}
    public static bool Korean(string key){
        if(!Has(key))return true;
        if(!hangul.ContainsKey(key)){
            bool ok=false;
            if(Card.Windows)using(var b=new Bitmap(1,1))using(var g=Graphics.FromImage(b))
            using(var font=new Font(Family(key),12)){
                IntPtr hf=font.ToHfont(),dc=g.GetHdc(),old=SelectObject(dc,hf);
                try{
                    var glyphs=new ushort[3];
                    ok=GetGlyphIndicesW(dc,"감사힣",3,glyphs,1)==3&&glyphs.All(i=>i!=65535&&i!=0);
                }finally{SelectObject(dc,old);g.ReleaseHdc(dc);DeleteObject(hf);}
            }
            hangul[key]=ok;
        }
        return hangul[key];
    }
    public static FontStyle Weight(FontFamily f,bool bold){
        return bold&&f.IsStyleAvailable(FontStyle.Bold)?FontStyle.Bold:FontStyle.Regular;
    }
}
partial class Card {
    public LetterStyle[] Styles;
    class Shape {
        public string Key;
        public GraphicsPath Path;
    }
    Shape[] shapes=new Shape[6];
    public void ClearLayouts(){
        foreach(var s in shapes)if(s!=null)s.Path.Dispose();
        Array.Clear(shapes,0,shapes.Length);
    }
    public Rectangle[] Regions(){
        var b=D.Bands;
        var blocks=new Rectangle[5];
        int[] order={0,6,2,4};
        for(int i=0;i<4;i++){
            int p=order[i];
            blocks[i]=new Rectangle(92,b[p],896,b[p+1]-b[p]);
        }
        if(String.IsNullOrEmpty(Date)){
            var date=blocks[2];
            int closest=new[]{0,1,3}.OrderBy(i=>Math.Min(Math.Abs(blocks[i].Top-date.Bottom),Math.Abs(blocks[i].Bottom-date.Top))).First();
            blocks[closest]=Rectangle.Union(blocks[closest],date);
            blocks[2]=Rectangle.Empty;
        }
        blocks[4]=new Rectangle(100,D.Deco=="double"?1823:1842,880,30);
        return blocks;
    }
    void DrawLetters(Graphics g){
        var st=Styles??LetterStyle.Defaults(D);
        var boxes=Regions();
        string[] values={D.Title,"신랑 "+Groom+"  ·  신부 "+Bride,Date,Message};
        for(int i=0;i<4;i++)Letter(g,i,values[i],boxes[i],st[i]);
        Letter(g,4,"GANGNAM SNAP",boxes[4],new LetterStyle("Marcellus",19,D.Accent){Tracking=6});
    }
    // Measure at fixed design scale. Store the actual outlines so screen DPI cannot affect wrapping.
    static GraphicsPath OutlineLine(string line,LetterStyle style,Graphics measure){
        var path=new GraphicsPath(FillMode.Winding);
        var chars=StringInfo.GetTextElementEnumerator(line);
        float x=0;
        bool supports=Typefaces.Korean(style.Face);
        string run="",last="";
        using(var fmt=new StringFormat(StringFormat.GenericTypographic)){
            fmt.FormatFlags|=StringFormatFlags.MeasureTrailingSpaces|StringFormatFlags.NoWrap;
            Action flush=()=>{
                if(run.Length==0)return;
                var f=Typefaces.Family(last);
                var weight=Typefaces.Weight(f,style.Bold);
                float baseline=100f*f.GetCellAscent(weight)/f.GetEmHeight(weight);
                path.AddString(run,f,(int)weight,100,new PointF(x,-baseline),fmt);
                using(var font=new Font(f,100,weight,GraphicsUnit.Pixel))
                    x+=measure.MeasureString(run,font,100000,fmt).Width+100f*style.Tracking/style.Size;
                run="";
            };
            while(chars.MoveNext()){
                string c=chars.GetTextElement();
                string key=(!supports&&c[0]>=0x1100)||(style.Face=="Nanum Pen"&&c=="·")?"Gowun Batang":style.Face;
                if(last!=key||style.Tracking!=0)flush();
                run+=c;last=key;
            }
            flush();
        }
        return path;
    }
    static GraphicsPath Compose(string value,Rectangle box,LetterStyle style,bool left,bool wrap){
        var result=new GraphicsPath(FillMode.Winding);
        var rows=new List<GraphicsPath>();
        try{
            using(var surface=new Bitmap(1,1))
            using(var measure=Graphics.FromImage(surface)){
                foreach(string paragraph in value.Replace("\r","").Split('\n')){
                    var full=OutlineLine(paragraph,style,measure);
                    float width=full.PointCount==0?0:full.GetBounds().Width*style.Size/100;
                    if(!wrap||width<=box.Width){rows.Add(full);continue;}
                    full.Dispose();
                    if(paragraph.Contains("  ·  ")&&paragraph.StartsWith("신랑 ")){
                        foreach(string person in paragraph.Split(new[]{"  ·  "},StringSplitOptions.None))
                            rows.Add(OutlineLine(person,style,measure));
                        continue;
                    }
                    int[] starts=StringInfo.ParseCombiningCharacters(paragraph);
                    int count=(int)Math.Ceiling(width/box.Width);
                    // Balance long paragraphs against the available vertical space.
                    count=Math.Min(count,Math.Max(2,(int)Math.Ceiling(Math.Sqrt(width*box.Height/(box.Width*style.Size*1.35f)))));
                    int step=(int)Math.Ceiling(starts.Length/(double)count);
                    for(int i=0;i<starts.Length;){
                        int end=Math.Min(starts.Length,i+step);
                        if(end<starts.Length)for(int j=end;j>i+step*2/3;j--)
                            if(paragraph[starts[j]]==' '){end=j;break;}
                        int stop=end==starts.Length?paragraph.Length:starts[end];
                        rows.Add(OutlineLine(paragraph.Substring(starts[i],stop-starts[i]).Trim(),style,measure));
                        i=end;
                        while(i<starts.Length&&paragraph[starts[i]]==' ')i++;
                    }
                }
            }
            float advance=Math.Max(style.Leading,rows.Max(p=>p.PointCount==0?0:p.GetBounds().Height)+8);
            for(int i=0;i<rows.Count;i++){
                var row=rows[i];if(row.PointCount==0)continue;
                var r=row.GetBounds();
                using(var m=new Matrix()){
                    m.Translate(-r.Left-(left?0:r.Width/2),i*advance-r.Top-r.Height/2);
                    row.Transform(m);
                }
                result.AddPath(row,false);
            }
            if(result.PointCount>0){
                var r=result.GetBounds();
                float k=Math.Min(style.Size/100f,Math.Min((box.Width-2)/r.Width,(box.Height-2)/r.Height));
                using(var m=new Matrix(k,0,0,k,box.Left+1+(left?0:(box.Width-2)/2f)-k*(left?r.Left:0),
                    box.Top+box.Height/2f-k*(r.Top+r.Height/2)))result.Transform(m);
            }
            return result;
        }catch{result.Dispose();throw;}
        finally{foreach(var p in rows)p.Dispose();}
    }
    void Letter(Graphics g,int id,string value,Rectangle box,LetterStyle style){
        if(string.IsNullOrWhiteSpace(value)||box.IsEmpty)return;
        string key=string.Join("|",box,style.Face,style.Size,style.Bold,style.Tracking,style.Leading,D.Left,value);
        if(shapes[id]==null||shapes[id].Key!=key){
            var path=Compose(value,box,style,D.Left&&id<4,id==1||id==3);
            if(shapes[id]!=null)shapes[id].Path.Dispose();
            shapes[id]=new Shape{Path=path,Key=key};
        }
        using(var brush=new SolidBrush(Color.FromArgb(style.Argb)))
            if(shapes[id].Path.PointCount>0)g.FillPath(brush,shapes[id].Path);
    }
    public bool Inside(int i){
        return shapes[i]==null||shapes[i].Path.PointCount==0||Regions()[i].Contains(Rectangle.Round(shapes[i].Path.GetBounds()));
    }
}
