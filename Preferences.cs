using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Globalization;

public class Preset {
    public int Design;
    public string Name;
    public LetterStyle[] Styles;
}
public class Preferences {
    public int Format;
    public bool Visible=true;
    public List<string> Recent=new List<string>(),Favorites=new List<string>();
    public List<Preset> Presets=new List<Preset>();
    public static Preferences Read(string file){
        if(!File.Exists(file))return new Preferences();
        using(var s=File.OpenRead(file))return (Preferences)new XmlSerializer(typeof(Preferences)).Deserialize(s);
    }
    public void Write(string file){
        Directory.CreateDirectory(Path.GetDirectoryName(file));
        string temp=file+"."+Guid.NewGuid();
        try{
            using(var s=File.Create(temp))new XmlSerializer(typeof(Preferences)).Serialize(s,this);
            if(File.Exists(file))File.Replace(temp,file,null);else File.Move(temp,file);
        }finally{if(File.Exists(temp))File.Delete(temp);}
    }
}
partial class Maker {
    Preferences prefs=new Preferences();
    string prefFile;
    bool updating;
    CheckBox displayDate=new CheckBox{Text="예식 날짜 표시",AutoSize=true};
    TextBox year,month,day;
    ComboBox format=new ComboBox();
    Label dateNote=new Label();
    static string[] formats={"yyyy년 M월 d일","yyyy.MM.dd","yyyy-MM-dd","MMMM d, yyyy"};
    string DateText(){
        if(!displayDate.Checked||year==null||month==null||day==null)return "";
        DateTime d;
        if(year.Text.Length!=4||month.Text.Length==0||day.Text.Length==0||
            !DateTime.TryParseExact(year.Text+month.Text.PadLeft(2,'0')+day.Text.PadLeft(2,'0'),"yyyyMMdd",
                CultureInfo.InvariantCulture,DateTimeStyles.None,out d))return "";
        return d.ToString(formats[prefs.Format],CultureInfo.InvariantCulture);
    }
    void Persist(){
        try{prefs.Write(prefFile);}
        catch{Warn("설정을 저장하지 못했습니다. 사용자 폴더 권한과 여유 공간을 확인하세요.");}
    }
    TextBox Digits(FlowLayoutPanel row,int n,string suffix){
        var t=new TextBox{MaxLength=n,Width=U(n==4?66:43),ImeMode=ImeMode.Disable,TextAlign=HorizontalAlignment.Center};
        t.KeyPress+=(s,e)=>e.Handled=!char.IsControl(e.KeyChar)&&(e.KeyChar<'0'||e.KeyChar>'9');
        t.TextChanged+=(s,e)=>{
            string digits=new string(t.Text.Where(c=>c>='0'&&c<='9').Take(n).ToArray());
            if(t.Text!=digits){t.Text=digits;t.SelectionStart=digits.Length;}
            if(message!=null)Sync();
        };
        row.Controls.Add(t);row.Controls.Add(new Label{Text=suffix,AutoSize=true,Margin=new Padding(0,U(6),U(4),0)});
        return t;
    }
    void Dates(){
        displayDate.Checked=prefs.Visible;
        fields.Controls.Add(displayDate);
        var row=new FlowLayoutPanel{Size=new Size(U(265),U(35)),WrapContents=false};
        year=Digits(row,4,"년");month=Digits(row,2,"월");day=Digits(row,2,"일");
        fields.Controls.Add(row);
        format.DropDownStyle=ComboBoxStyle.DropDownList;format.Width=U(258);
        foreach(var f in formats)format.Items.Add(new DateTime(2026,12,17).ToString(f,CultureInfo.InvariantCulture));
        format.SelectedIndex=prefs.Format;
        fields.Controls.Add(format);
        dateNote.Size=new Size(U(258),U(23));dateNote.ForeColor=Color.Firebrick;
        fields.Controls.Add(dateNote);
        row.Enabled=format.Enabled=prefs.Visible;
        EventHandler changed=(s,e)=>{
            prefs.Format=format.SelectedIndex;
            row.Enabled=format.Enabled=prefs.Visible=displayDate.Checked;
            Sync();Persist();
        };
        format.SelectedIndexChanged+=changed;displayDate.CheckedChanged+=changed;
    }
    int active;
    Preset current;
    ComboBox choices=new ComboBox(),part=new ComboBox(),group=new ComboBox();
    TextBox search=new TextBox();
    ListBox faces=new ListBox();
    NumericUpDown size,track,leading;
    CheckBox bold=new CheckBox{Text="굵게",AutoSize=true};
    Button color,favorite;
    Label selected=new Label();
    FlowLayoutPanel details=new FlowLayoutPanel();
    LetterStyle Editing{get{return card.Styles[Math.Max(0,part.SelectedIndex)];}}
    void RefreshPresets(){
        updating=true;
        choices.Items.Clear();
        foreach(var item in prefs.Presets.Where(p=>!string.IsNullOrEmpty(p.Name)))choices.Items.Add(item.Name);
        choices.SelectedIndex=current==null||string.IsNullOrEmpty(current.Name)?-1:choices.Items.IndexOf(current.Name);
        updating=false;
    }
    void ApplyPreset(int i,Preset preset){
        active=i;current=preset;
        card.Styles=preset==null?LetterStyle.Defaults(card.D):preset.Styles.Select(s=>s.Copy()).ToArray();
        var missing=card.Styles.Where(s=>!Typefaces.Has(s.Face)).Select(s=>s.Face).Distinct().ToArray();
        if(missing.Length>0)Warn("이 PC에서 찾을 수 없어 고운바탕으로 표시합니다.\n"+string.Join(", ",missing));
        if(size!=null){RefreshPresets();ShowStyle();}
        canvas.Invalidate();
    }
    string AskName(string previous){
        using(var dialog=new Form{Text="나만의 디자인 이름",ClientSize=new Size(U(320),U(110)),
            StartPosition=FormStartPosition.CenterParent,Font=Font,MinimizeBox=false,MaximizeBox=false}){
            var input=new TextBox{Text=previous,MaxLength=30,Width=U(280),Location=new Point(U(16),U(14))};
            var ok=ActionButton("확인",()=>dialog.DialogResult=DialogResult.OK,100,true);
            ok.Location=new Point(U(198),U(58));
            dialog.Controls.Add(input);dialog.Controls.Add(ok);dialog.AcceptButton=ok;
            if(dialog.ShowDialog(this)!=DialogResult.OK)return null;
            string name=input.Text.Trim();
            if(name.Length==0||prefs.Presets.Any(p=>p.Name==name)){Warn("비어 있거나 이미 사용 중인 이름입니다.");return null;}
            return name;
        }
    }
    void SaveStyle(string name){
        var p=prefs.Presets.FirstOrDefault(v=>v.Design==active&&v.Name==name);
        if(p==null){p=new Preset{Name=name,Design=active};prefs.Presets.Add(p);}
        p.Styles=card.Styles.Select(s=>s.Copy()).ToArray();
        current=p;RefreshPresets();Persist();
    }
    void Caption(string text){
        details.Controls.Add(new Label{Text=text,AutoSize=true,MaximumSize=new Size(U(250),0),Padding=new Padding(0,U(5),0,U(2))});
    }
    void ListField(ComboBox box,params string[] labels){
        box.Width=U(248);box.DropDownStyle=ComboBoxStyle.DropDownList;
        details.Controls.Add(box);
        if(labels.Length>0){box.Items.AddRange(labels);box.SelectedIndex=0;}
    }
    NumericUpDown Number(string title,int min,int max,Action<int> set){
        var row=new FlowLayoutPanel{Size=new Size(U(249),U(34)),WrapContents=false};
        row.Controls.Add(new Label{Text=title,Width=U(126),Height=U(28),TextAlign=ContentAlignment.MiddleLeft});
        var num=new NumericUpDown{Width=U(106),Minimum=min,Maximum=max};
        num.ValueChanged+=(s,e)=>{if(!updating){set((int)num.Value);canvas.Invalidate();}};
        row.Controls.Add(num);details.Controls.Add(row);return num;
    }
    void ShowStyle(){
        updating=true;
        var a=Editing;
        selected.Text=a.Face;
        size.Value=a.Size;track.Value=a.Tracking;leading.Value=a.Leading;
        color.BackColor=Color.FromArgb(a.Argb);
        color.ForeColor=color.BackColor.GetBrightness()>.55?Color.Black:Color.White;
        bold.Enabled=Typefaces.Family(a.Face).IsStyleAvailable(FontStyle.Bold);
        bold.Checked=bold.Enabled&&a.Bold;
        favorite.Text=prefs.Favorites.Contains(a.Face)?"★ 즐겨찾기 해제":"☆ 즐겨찾기 등록";
        faces.SelectedItem=a.Face;
        updating=false;canvas.Invalidate();
    }
    void ListFonts(){
        updating=true;faces.BeginUpdate();faces.Items.Clear();
        IEnumerable<string> keys=Typefaces.Bundled;
        switch(group.SelectedIndex){
            case 0:keys=prefs.Recent.Concat(Typefaces.Bundled).Concat(Typefaces.Installed);break;
            case 2:keys=Typefaces.Installed;break;
            case 3:keys=prefs.Favorites;break;
            case 4:keys=prefs.Recent;break;
        }
        foreach(string k in keys.Distinct().Where(Typefaces.Has))
            if(k.IndexOf(search.Text.Trim(),StringComparison.OrdinalIgnoreCase)>=0)faces.Items.Add(k);
        faces.EndUpdate();updating=false;
    }
    void FontControls(){
        Button toggle=null;
        toggle=ActionButton("글자 설정  ＋",()=>{
            if(details.Parent!=null)fields.Controls.Remove(details);
            else{
                fields.Controls.Add(details);
                fields.Controls.SetChildIndex(details,fields.Controls.GetChildIndex(toggle)+1);
                details.Visible=true;ListFonts();
            }
            toggle.Text=details.Parent==null?"글자 설정  ＋":"글자 설정  －";
            fields.ScrollControlIntoView(toggle);
        },258);
        fields.Controls.Add(toggle);
        details.Visible=false;details.AutoSize=true;details.WrapContents=false;
        details.FlowDirection=FlowDirection.TopDown;
        details.VisibleChanged+=(s,e)=>toggle.Text=details.Visible?"글자 설정  －":"글자 설정  ＋";
        ListField(part,"메인 제목","신랑·신부 이름","예식 날짜","감사 인사말");
        selected.Size=new Size(U(250),U(26));selected.AutoEllipsis=true;details.Controls.Add(selected);
        ListField(group,"전체 · 최근 사용 순","기본 제공 폰트","PC에 설치된 폰트","즐겨찾기","최근 사용");
        Caption("폰트 이름 검색");
        search.Width=U(248);details.Controls.Add(search);
        faces.Size=new Size(U(248),U(156));faces.DrawMode=DrawMode.OwnerDrawFixed;faces.ItemHeight=U(48);
        faces.DrawItem+=(s,e)=>{
            if(e.Index<0||e.Index>=faces.Items.Count)return;
            e.DrawBackground();string key=(string)faces.Items[e.Index];
            using(var ink=new SolidBrush(e.ForeColor)){
                e.Graphics.DrawString(key,Font,ink,e.Bounds.X+2,e.Bounds.Y);
                using(var f=new Font(Typefaces.Family(key),U(19),FontStyle.Regular,GraphicsUnit.Pixel))
                    e.Graphics.DrawString(Typefaces.Korean(key)?"감사합니다  Love":"Thank You",f,ink,e.Bounds.X+2,e.Bounds.Y+U(20));
            }
        };
        details.Controls.Add(faces);
        group.SelectedIndexChanged+=(s,e)=>ListFonts();search.TextChanged+=(s,e)=>ListFonts();
        faces.SelectedIndexChanged+=(s,e)=>{
            if(updating||faces.SelectedIndex<0)return;
            string key=(string)faces.SelectedItem;
            Editing.Face=key;Editing.Bold=false;
            prefs.Recent.Remove(key);prefs.Recent.Insert(0,key);
            prefs.Recent=prefs.Recent.Take(8).ToList();Persist();ShowStyle();
        };
        favorite=ActionButton("",()=>{
            if(!prefs.Favorites.Remove(Editing.Face))prefs.Favorites.Add(Editing.Face);
            Persist();ListFonts();ShowStyle();
        },246);
        details.Controls.Add(favorite);
        Caption("PC 폰트는 사용 전 상업적 이용 조건을 확인하세요.");
        size=Number("크기 (px)",10,280,v=>Editing.Size=v);
        track=Number("자간 (px)",0,24,v=>Editing.Tracking=v);
        leading=Number("줄 간격 (%)",110,240,v=>Editing.Leading=v);
        details.Controls.Add(bold);bold.CheckedChanged+=(s,e)=>{if(!updating){Editing.Bold=bold.Checked;canvas.Invalidate();}};
        color=ActionButton("글자 색상",()=>{
            using(var d=new ColorDialog{Color=Color.FromArgb(Editing.Argb),FullOpen=true}){
                if(d.ShowDialog()==DialogResult.OK){Editing.Argb=d.Color.ToArgb();ShowStyle();}
            }
        },246);
        details.Controls.Add(color);
        details.Controls.Add(ActionButton("이 항목 기본값 복원",()=>{card.Styles[part.SelectedIndex]=LetterStyle.Defaults(card.D)[part.SelectedIndex];ShowStyle();},246));
        part.SelectedIndexChanged+=(s,e)=>{ListFonts();ShowStyle();};
        ListFonts();
        details.Controls.Add(ActionButton("현재 디자인 설정 저장",()=>SaveStyle(current==null?"":current.Name),246,true));
        details.Controls.Add(ActionButton("나만의 디자인으로 저장",()=>{string n=AskName("");if(n!=null)SaveStyle(n);},246));
        details.Controls.Add(ActionButton("기본 디자인 복원",()=>{
            if(!Confirm("이 디자인에 저장한 기본 설정 변경을 지우고 원래 서체로 복원할까요? 이름을 붙인 디자인은 유지됩니다."))return;
            prefs.Presets.RemoveAll(p=>p.Design==active&&string.IsNullOrEmpty(p.Name));Persist();SelectDesign(active);
        },246));
        Caption("나만의 디자인");ListField(choices);
        choices.SelectedIndexChanged+=(s,e)=>{
            if(updating||choices.SelectedIndex<0)return;
            var p=prefs.Presets.First(v=>v.Name==(string)choices.SelectedItem);
            SelectDesign(p.Design,p);
        };
        details.Controls.Add(ActionButton("이름 변경",()=>{
            if(choices.SelectedIndex<0){Warn("나만의 디자인을 선택해 주세요.");return;}
            string n=AskName(current.Name);if(n!=null){current.Name=n;RefreshPresets();Persist();}
        },246));
        details.Controls.Add(ActionButton("선택한 디자인 삭제",()=>{
            if(choices.SelectedIndex<0){Warn("나만의 디자인을 선택해 주세요.");return;}
            if(Confirm(current.Name+" 디자인을 삭제할까요?")){prefs.Presets.Remove(current);Persist();SelectDesign(active);}
        },246));
    }
}
