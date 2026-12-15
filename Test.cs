using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Diagnostics;
partial class Maker {
    static void Check(bool ok,string what){if(!ok)throw new Exception(what);}
    void Test(string root){
        folder=Path.Combine(Path.GetFullPath(root),"검증-"+Guid.NewGuid());
        Directory.CreateDirectory(folder);
        Console.WriteLine(folder);
        Show();Application.DoEvents();
        Check(designs.Count==10&&canvas.Width>100,"startup");
        string a=Path.Combine(folder,"가로.jpeg"),b=Path.Combine(folder,"세로.png");
        foreach(var p in new[]{a,b}){
            using(var img=new Bitmap(p==a?6000:900,p==a?4000:1600)){
                using(var g=Graphics.FromImage(img)){
                    g.Clear(Color.SteelBlue);
                    g.FillEllipse(Brushes.PeachPuff,img.Width/4,img.Height/5,img.Width/2,img.Height/2);
                    g.FillRectangle(Brushes.IndianRed,0,0,img.Width/3,img.Height);
                }
                img.Save(p,p==a?ImageFormat.Jpeg:ImageFormat.Png);
            }
        }
        // APP1 Exif little-endian IFD with orientation 6 (90 degrees clockwise).
        string rotated=Path.Combine(folder,"회전.jpg");
        using(var tiny=new Bitmap(120,80))
        using(var bytes=new MemoryStream()){
            tiny.Save(bytes,ImageFormat.Jpeg);
            byte[] exif={255,225,0,34,69,120,105,102,0,0,73,73,42,0,8,0,0,0,1,0,18,1,3,0,1,0,0,0,6,0,0,0,0,0,0,0};
            using(var file=File.Create(rotated)){
                file.Write(bytes.GetBuffer(),0,2);
                file.Write(exif,0,exif.Length);
                file.Write(bytes.GetBuffer(),2,(int)bytes.Length-2);
            }
        }
        using(var image=Card.Read(rotated))Check(image.Width==80&&image.Height==120,"EXIF orientation");
        string bad=Path.Combine(folder,"bad.jpg");File.WriteAllText(bad,"x");
        bool rejected=false;try{using(Card.Read(bad)){} }catch{rejected=true;}Check(rejected,"bad image");
        for(int i=0;i<30;i++){
            var p=i==0?a:b;
            ReplacePhoto(Card.Read(p),p);
            Check(card.Photo.Width==(i==0?4800:900),"size");
            groom.Text=i%2==0?"가나다":"Alexander";bride.Text="테스트";
            date.Text="2026. 12. 15";
            if(i>=10)message.Text="감사합니다\r\nThank you";
            SelectDesign(i%10);Application.DoEvents();
            Check(card.Groom==groom.Text&&card.Message==message.Text.Trim(),"inputs");
            card.Move(20,30,1.5f);Check(card.Zoom==1.5f&&card.X>0,"zoom");
            card.Move(0,0,.5f);Check(card.Zoom==1,"reverse");
            card.Reset();
            if(i==0){
                using(var screenshot=new Bitmap(Width,Height)){DrawToBitmap(screenshot,ClientRectangle);screenshot.Save(Path.Combine(folder,"ui.png"),ImageFormat.Png);}
            }
            string output=Target(i>=10);
            card.Export(output,i>=10,File.Exists(output));
            using(var result=new Bitmap(output)){
                Check(result.Width==1080&&result.Height==1920,"resolution");
                Check(result.RawFormat.Guid==(i>=10?ImageFormat.Jpeg:ImageFormat.Png).Guid,"format");
                if(i<10){
                    result.Save(Path.Combine(folder,i+".png"),ImageFormat.Png);
                    using(var small=new Bitmap(360,640)){
                        using(var g=Graphics.FromImage(small))card.Draw(g,360);
                        long diff=0;
                        for(int y=0;y<640;y+=4)for(int x=0;x<360;x+=4)
                            diff+=Math.Abs(small.GetPixel(x,y).R-result.GetPixel(x*3+1,y*3+1).R);
                        Console.WriteLine("red MAE "+diff/14400.0);
                        Check(diff<14400*14,"preview");
                    }
                }
            }
            original=output;rejected=false;
            try{Target(i>=10);}catch(InvalidOperationException){rejected=true;}
            Check(rejected,"original");
            var design=card.D;ClearCard();Check(card.D==design&&card.Photo==null&&card.Groom==""&&card.Message==Card.Default,"reset");
            if(i%5==4)Console.WriteLine((i+1)+" RSS MiB "+Process.GetCurrentProcess().WorkingSet64/1048576);
        }
        Close();
    }
}
