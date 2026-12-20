using System;
using System.IO;
using System.Linq;
using System.Xml;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Threading.Tasks;
[assembly:System.Reflection.AssemblyVersion("0.2.1.0")]

class Canvas:Panel {
    public Canvas(){DoubleBuffered=true;}
}
partial class Maker:Form {
    Card card=new Card();
    List<Design> designs=new List<Design>();
    List<Button> thumbs=new List<Button>();
    Canvas canvas=new Canvas();
    Panel stage=new Panel();
    FlowLayoutPanel fields=new FlowLayoutPanel();
    TextBox groom,bride,message;
    Label location=new Label(),status=new Label();
    string folder=Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),original;
    string settings=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ThanksCardMaker","folder.txt");
    Color green=Color.FromArgb(30,83,72);
    float dpi,view=1;
    bool loading;
    int U(int n){return (int)Math.Round(n*dpi);}
    Button ActionButton(string title,Action click,int width,bool primary=false){
        var b=new Button{Text=title,Width=U(width),Height=U(36),FlatStyle=FlatStyle.Flat,
            BackColor=primary?green:Color.White,ForeColor=primary?Color.White:green,
            Cursor=Cursors.Hand,Margin=new Padding(U(4))};
        b.FlatAppearance.BorderColor=primary?green:Color.Gainsboro;
        b.Click+=(s,e)=>click();return b;
    }
    TextBox Input(string label,int max,string value=""){
        fields.Controls.Add(new Label{Text=label,Size=new Size(U(258),U(28)),TextAlign=ContentAlignment.BottomLeft});
        var t=new TextBox{Width=U(258),MaxLength=max,Multiline=value!="",Height=U(153),Text=value,
            ScrollBars=value==""?ScrollBars.None:ScrollBars.Vertical};
        t.TextChanged+=(s,e)=>Sync();fields.Controls.Add(t);return t;
    }
    void Sync(){
        card.Groom=groom.Text.Trim();card.Bride=bride.Text.Trim();
        card.Date=DateText();
        dateNote.Text=displayDate.Checked&&card.Date==""&&year.Text+month.Text+day.Text!=""?"날짜 확인 필요 · 출력에서 제외됩니다":"";
        card.Message=message.Text.Trim();
        canvas.Invalidate();status.Text="";
    }
    void SelectDesign(int i,Preset preset=null){
        card.ClearLayouts();card.D=designs[i];card.Reset();
        ApplyPreset(i,preset??prefs.Presets.FirstOrDefault(p=>p.Design==i&&string.IsNullOrEmpty(p.Name)));
        for(int j=0;j<thumbs.Count;j++){
            thumbs[j].BackColor=j==i?green:Color.White;
            thumbs[j].ForeColor=j==i?Color.White:green;
        }
        canvas.Invalidate();
    }
    void Fit(){
        int w=(int)(Math.Min(stage.ClientSize.Width-36,(stage.ClientSize.Height-36)*9/16)*view);
        w=Math.Max(90,w/9*9);
        stage.AutoScrollPosition=Point.Empty;
        canvas.SetBounds(Math.Max(0,(stage.Width-w)/2),Math.Max(0,(stage.Height-w*16/9)/2),w,w*16/9);
        canvas.Invalidate();
    }
    public Maker(string testRoot=null){
        if(testRoot!=null)settings=Path.Combine(testRoot,Guid.NewGuid().ToString(),"folder.txt");
        prefFile=Path.Combine(Path.GetDirectoryName(settings),"styles.xml");
        try{prefs=Preferences.Read(prefFile);}catch{Warn("글자 설정을 읽을 수 없어 기본값으로 시작합니다.");}
        using(var g=CreateGraphics())dpi=g.DpiX/96;
        if(Card.Windows)Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        Font=new Font("Malgun Gothic",10);
        AutoScaleMode=AutoScaleMode.None;
        MinimumSize=new Size(Math.Min(Screen.PrimaryScreen.WorkingArea.Width,U(800)),U(435));
        Size=new Size(U(1230),U(842));WindowState=FormWindowState.Maximized;
        Text="강남스냅 Thank You Card Maker   ·   v0.2.1";BackColor=Color.White;ForeColor=green;
        try{if(File.Exists(settings))folder=File.ReadAllText(settings);}catch{status.Text="저장 위치를 다시 지정해 주세요.";}
        var left=new FlowLayoutPanel{Dock=DockStyle.Left,Width=U(208),AutoScroll=true,WrapContents=false,FlowDirection=FlowDirection.TopDown,Padding=new Padding(U(9))};
        left.Controls.Add(new Label{Text="디자인 선택",Size=new Size(U(165),U(34)),TextAlign=ContentAlignment.MiddleLeft});
        var doc=new XmlDocument{XmlResolver=null};doc.Load("templates.xml");
        foreach(XmlElement el in doc.SelectNodes("/cards/card")){
            int i=designs.Count;var d=new Design(el);designs.Add(d);
            var b=ActionButton((i+1).ToString("00")+"   "+d.Name,()=>SelectDesign(i),165);
            b.Height=U(205);b.TextImageRelation=TextImageRelation.ImageAboveText;
            int w=9*U(10);
            var img=new Bitmap(w,w*16/9);
            var sample=new Card{D=d,Groom="이름",Bride="이름"};
            using(var g=Graphics.FromImage(img))sample.Draw(g,w);
            sample.ClearLayouts();
            b.Image=img;thumbs.Add(b);left.Controls.Add(b);
        }

        fields.Dock=DockStyle.Right;fields.Width=U(310);fields.FlowDirection=FlowDirection.TopDown;
        fields.WrapContents=false;fields.AutoScroll=true;fields.Padding=new Padding(U(12));
        fields.Controls.Add(ActionButton("사진 불러오기  /  변경",Choose,258,true));
        fields.Controls.Add(ActionButton("사진 위치 초기화",()=>{card.Reset();canvas.Invalidate();},258));
        groom=Input("신랑 이름",48);bride=Input("신부 이름",48);Dates();
        message=Input("감사 문구",500,Card.Default);
        FontControls();SelectDesign(0);
        fields.Controls.Add(ActionButton("저장 위치 선택",PickFolder,258));
        location.Size=new Size(U(258),U(32));location.AutoEllipsis=true;location.Text=folder;
        fields.Controls.Add(location);
        fields.Controls.Add(ActionButton("감사카드 저장  ·  JPG",()=>SaveCard(true),258,true));
        status.Size=new Size(U(258),U(70));fields.Controls.Add(status);
        var bottom=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=U(53),Padding=new Padding(U(5)),BackColor=Color.WhiteSmoke,AutoScroll=true,WrapContents=false};
        bottom.Controls.Add(ActionButton("새 카드 만들기",()=>{if(!loading&&Confirm("현재 입력을 지우고 새 카드를 만드시겠습니까?"))ClearCard();},136));
        bottom.Controls.Add(ActionButton("JPG 저장",()=>SaveCard(true),108,true));
        bottom.Controls.Add(ActionButton("PNG 저장",()=>SaveCard(false),108));
        bottom.Controls.Add(ActionButton("저장 폴더 열기",()=>{try{System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(folder){UseShellExecute=true});}catch{Warn("저장 폴더를 열 수 없습니다.");}},140));
        var middle=new Panel{Dock=DockStyle.Fill,BackColor=Color.FromArgb(229,233,229)};
        var toolbar=new FlowLayoutPanel{Dock=DockStyle.Top,Height=U(48),AutoScroll=true,WrapContents=false};
        toolbar.Controls.Add(ActionButton("축소",()=>{view=Math.Max(.5f,view-.25f);Fit();},62));
        toolbar.Controls.Add(ActionButton("화면 맞춤",()=>{view=1;Fit();},96));
        toolbar.Controls.Add(ActionButton("확대",()=>{view=Math.Min(3,view+.25f);Fit();},62));
        stage.Dock=DockStyle.Fill;stage.AutoScroll=true;stage.Controls.Add(canvas);
        middle.Controls.Add(stage);middle.Controls.Add(toolbar);
        Controls.Add(middle);Controls.Add(fields);Controls.Add(left);Controls.Add(bottom);
        stage.Resize+=(s,e)=>Fit();Shown+=(s,e)=>Fit();
        canvas.Paint+=(s,e)=>card.Draw(e.Graphics,canvas.Width);
        Point last=Point.Empty;bool drag=false;
        canvas.MouseDown+=(s,e)=>{canvas.Focus();last=e.Location;drag=e.Button==MouseButtons.Left;};
        canvas.MouseMove+=(s,e)=>{
            if(!drag||e.Button!=MouseButtons.Left)return;
            float k=1080f/canvas.Width;card.Move((e.X-last.X)*k,(e.Y-last.Y)*k,1);
            last=e.Location;canvas.Invalidate();
        };
        canvas.MouseUp+=(s,e)=>drag=false;
        canvas.MouseWheel+=(s,e)=>{card.Move(0,0,e.Delta>0?1.1f:1/1.1f);canvas.Invalidate();
            var a=e as HandledMouseEventArgs;if(a!=null)a.Handled=true;};
        canvas.Cursor=Cursors.SizeAll;
        AllowDrop=true;DragEnter+=(s,e)=>{if(!loading&&e.Data.GetDataPresent(DataFormats.FileDrop))e.Effect=DragDropEffects.Copy;};
        DragDrop+=(s,e)=>{var paths=e.Data.GetData(DataFormats.FileDrop) as string[];if(paths!=null&&paths.Length>0)LoadPhoto(paths[0]);};
        FormClosing+=(s,e)=>e.Cancel=loading;
        FormClosed+=(s,e)=>{
            if(card.Photo!=null)card.Photo.Dispose();
            card.ClearLayouts();
            foreach(var b in thumbs)b.Image.Dispose();
            foreach(var d in designs)if(d.Background!=null)d.Background.Dispose();
        };
    }
    void ClearCard(){
        groom.Clear();bride.Clear();year.Clear();month.Clear();day.Clear();message.Text=Card.Default;
        if(card.Photo!=null)card.Photo.Dispose();card.Photo=null;original=null;card.ClearLayouts();card.Reset();Sync();
    }
    void Choose(){
        using(var dlg=new OpenFileDialog{Filter="사진 파일|*.jpg;*.jpeg;*.png",RestoreDirectory=true})
            if(dlg.ShowDialog()==DialogResult.OK)LoadPhoto(dlg.FileName);
    }
    void ReplacePhoto(Bitmap b,string path){
        var previous=card.Photo;card.Photo=b;original=path;card.Reset();
        if(previous!=null)previous.Dispose();canvas.Invalidate();
    }
    async void LoadPhoto(string path){
        if(loading)return;
        loading=true;UseWaitCursor=true;fields.Enabled=false;status.Text="사진을 불러오는 중입니다.";
        try{
            var b=await Task.Run(()=>Card.Read(path));
            ReplacePhoto(b,path);status.Text="사진을 드래그하거나 휠로 확대하세요.";
        }catch{status.Text="";Warn("사진을 열 수 없습니다. JPG 또는 PNG 형식과 파일 손상 여부를 확인해 주세요.");}
        finally{loading=false;UseWaitCursor=false;fields.Enabled=true;}
    }
    void PickFolder(){
        using(var d=new FolderBrowserDialog{SelectedPath=folder,Description="감사카드를 저장할 폴더를 선택하세요."}){
            if(d.ShowDialog()!=DialogResult.OK)return;
            location.Text=folder=d.SelectedPath;
            try{Directory.CreateDirectory(Path.GetDirectoryName(settings));File.WriteAllText(settings,folder);}
            catch{Warn("다음 실행을 위해 저장 위치를 기억할 수 없습니다.");}
        }
    }
    void Warn(string s){MessageBox.Show(this,s,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
    bool Confirm(string s){return MessageBox.Show(this,s,Text,MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes;}
    string Target(bool jpg){
        string n=card.Groom+"_"+card.Bride+"_감사카드"+(jpg?".jpg":".png");
        foreach(char c in Path.GetInvalidFileNameChars())n=n.Replace(c,'_');
        string p=Path.GetFullPath(Path.Combine(folder,n));
        if(string.Equals(p,Path.GetFullPath(original),StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException();
        return p;
    }
    void SaveCard(bool jpg){
        if(loading)return;
        if(card.Photo==null||card.Groom==""||card.Bride==""){Warn("사진과 신랑, 신부 이름을 입력해 주세요.");return;}
        if(!Directory.Exists(folder)){Warn("저장 위치를 다시 선택해 주세요.");return;}
        try{
            string p=Target(jpg);bool exists=File.Exists(p);
            if(exists&&!Confirm(p+"\n이미 있는 파일을 덮어쓰시겠습니까?"))return;
            card.Export(p,jpg,exists);status.Text="저장 완료  ·  "+Path.GetFileName(p);
            MessageBox.Show(this,"저장 완료\n"+p,Text);
        }catch(InvalidOperationException){Warn("원본 사진 보호를 위해 다른 저장 위치를 선택해 주세요.");}
        catch{Warn("저장하지 못했습니다. 폴더 권한, 파일 사용 여부와 디스크 공간을 확인해 주세요.");}
    }
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern bool SetProcessDPIAware();
    [STAThread]
    static int Main(string[] args){
        try{
            Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);
            if(Card.Windows)SetProcessDPIAware();
            Application.EnableVisualStyles();Card.Init();
            using(var app=new Maker(args.Length==2&&args[0]=="--test"?args[1]:null)){
                if(args.Length==2&&args[0]=="--test")app.Test(args[1]);
                else Application.Run(app);
            }
            return 0;
        }catch(Exception ex){
            if(args.Length>0)Console.Error.WriteLine(ex);
            else MessageBox.Show("프로그램 오류가 발생했습니다. 설치 파일과 템플릿을 확인해 주세요.\n"+ex.Message);
            return 1;
        }
    }
}
