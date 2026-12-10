using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class SimulatorBootstrap : MonoBehaviour
{
    const string NameKey = "sim.name";
    const string PasswordKey = "sim.password";
    const string SaltKey = "sim.salt";
    const string DeviceKey = "sim.device";
    const string ThemeKey = "sim.theme";
    const string WallpaperKey = "sim.wallpaper";

    Canvas canvas;
    Font font;
    GameObject root;
    GameObject phone;
    Text status;
    string displayName;
    string draftName = "";
    string draftPassword = "";
    int device;
    int theme;
    int wallpaper;

    void Start()
    {
        device = PlayerPrefs.GetInt(DeviceKey, 0);
        theme = PlayerPrefs.GetInt(ThemeKey, 0);
        wallpaper = PlayerPrefs.GetInt(WallpaperKey, 0);
        font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        BuildCanvas();
        if (PlayerPrefs.HasKey(PasswordKey)) ShowLock();
        else ShowWelcome();
    }

    void BuildCanvas()
    {
        var go = new GameObject("SimulatorCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1440, 900);
        var es = new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem), typeof(UnityEngine.EventSystems.StandaloneInputModule));
        root = new GameObject("Root", typeof(RectTransform));
        root.transform.SetParent(canvas.transform, false);
        Stretch(root.GetComponent<RectTransform>());
    }

    void Clear()
    {
        for (int i = root.transform.childCount - 1; i >= 0; i--)
            Destroy(root.transform.GetChild(i).gameObject);
    }

    Color Background()
    {
        if (theme == 1) return new Color(0.055f, 0.075f, 0.16f);
        if (theme == 2) return new Color(0.12f, 0.09f, 0.18f);
        return new Color(0.07f, 0.08f, 0.11f);
    }

    void ShowWelcome()
    {
        Clear();
        Panel(root.transform, Background(), new Vector2(0,0), new Vector2(1,1), Vector2.zero, Vector2.zero);
        Label(root.transform, "iPhone 27 Simulator", 42, new Vector2(0.5f,0.68f), new Vector2(700,80));
        Label(root.transform, "A little phone world on your desktop", 20, new Vector2(0.5f,0.59f), new Vector2(700,50));
        Button(root.transform, "Set up your phone", new Vector2(0.5f,0.43f), new Vector2(280,64), ShowSetup);
        Label(root.transform, "Independent simulation • Not an Apple product", 14, new Vector2(0.5f,0.08f), new Vector2(700,35));
    }

    void ShowSetup()
    {
        Clear();
        Panel(root.transform, Background(), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Label(root.transform, "Set up your iPhone", 36, new Vector2(.5f,.82f), new Vector2(700,65));
        Label(root.transform, "Choose a display name", 18, new Vector2(.5f,.68f), new Vector2(500,35));
        Input(root.transform, "Your name", new Vector2(.5f,.61f), out InputField nameInput);
        Label(root.transform, "Create a local simulator password", 18, new Vector2(.5f,.49f), new Vector2(600,35));
        Input(root.transform, "Password (4+ characters)", new Vector2(.5f,.42f), out InputField passInput, true);
        Label(root.transform, "This password only unlocks this local simulator.", 14, new Vector2(.5f,.34f), new Vector2(600,30));
        Button(root.transform, "Finish setup", new Vector2(.5f,.23f), new Vector2(240,58), () =>
        {
            string n = nameInput.text.Trim();
            string p = passInput.text;
            if (n.Length < 2 || p.Length < 4) { ShowMessage("Enter a name and a password of at least 4 characters.", ShowSetup); return; }
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            PlayerPrefs.SetString(NameKey, n);
            PlayerPrefs.SetString(SaltKey, Convert.ToBase64String(salt));
            PlayerPrefs.SetString(PasswordKey, Hash(p, salt));
            PlayerPrefs.Save();
            displayName = n;
            ShowHome();
        });
    }

    string Hash(string password, byte[] salt)
    {
        using (var sha = SHA256.Create())
        {
            byte[] input = Encoding.UTF8.GetBytes(password);
            byte[] all = new byte[salt.Length + input.Length];
            Buffer.BlockCopy(salt, 0, all, 0, salt.Length);
            Buffer.BlockCopy(input, 0, all, salt.Length, input.Length);
            return Convert.ToBase64String(sha.ComputeHash(all));
        }
    }

    void ShowLock()
    {
        Clear();
        Panel(root.transform, Background(), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Label(root.transform, DateTime.Now.ToString("HH:mm"), 58, new Vector2(.5f,.67f), new Vector2(500,90));
        Label(root.transform, "Welcome back, " + PlayerPrefs.GetString(NameKey, "User"), 20, new Vector2(.5f,.57f), new Vector2(600,45));
        Input(root.transform, "Simulator password", new Vector2(.5f,.45f), out InputField pass, true);
        Button(root.transform, "Unlock", new Vector2(.5f,.34f), new Vector2(220,56), () =>
        {
            byte[] salt = Convert.FromBase64String(PlayerPrefs.GetString(SaltKey, ""));
            if (Hash(pass.text, salt) == PlayerPrefs.GetString(PasswordKey, "")) ShowHome();
            else ShowMessage("Incorrect password.", ShowLock);
        });
    }

    void ShowHome()
    {
        displayName = PlayerPrefs.GetString(NameKey, "User");
        Clear();
        Panel(root.transform, new Color(.035f,.04f,.07f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Label(root.transform, "iPhone 27 Simulator", 24, new Vector2(.5f,.95f), new Vector2(600,45));
        CreatePhone();
        Label(phone.transform, DateTime.Now.ToString("HH:mm"), 34, new Vector2(.5f,.88f), new Vector2(260,50));
        Label(phone.transform, "Hello, " + displayName, 18, new Vector2(.5f,.80f), new Vector2(280,35));
        string[] apps = {"Messages","App Store","Settings","Photos","Safari","Music"};
        Action[] actions = {ShowMessages,ShowStore,ShowSettings,ShowPhotos,ShowSafari,ShowMusic};
        for(int i=0;i<apps.Length;i++)
        {
            int col=i%3, row=i/3;
            Button(phone.transform, apps[i], new Vector2(.25f+col*.25f,.56f-row*.20f), new Vector2(112,82), actions[i]);
        }
        Button(phone.transform, "Lock", new Vector2(.5f,.08f), new Vector2(110,42), ShowLock);
        Label(root.transform, "Device: " + new[]{"Pro Max","Future","Duo"}[device] + "  •  Theme: " + new[]{"Realistic","Glass","Mixed"}[theme], 16, new Vector2(.5f,.06f), new Vector2(700,35));
    }

    void CreatePhone()
    {
        float width = device == 2 ? 520 : 360;
        float height = device == 2 ? 570 : 690;
        phone = Panel(root.transform, new Color(.10f,.11f,.15f), new Vector2(.5f,.51f), new Vector2(.5f,.51f), new Vector2(width,height), Vector2.zero);
        var img = phone.GetComponent<Image>();
        img.color = theme == 1 ? new Color(.20f,.25f,.38f,.94f) : new Color(.12f,.13f,.17f,1);
        Panel(phone.transform, WallpaperColor(), new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Vector2(width-24,height-24), Vector2.zero);
        if(device==2) Label(phone.transform,"DUO",12,new Vector2(.5f,.98f),new Vector2(80,22));
    }

    Color WallpaperColor()
    {
        Color[] colors = {new Color(.12f,.22f,.43f),new Color(.29f,.12f,.39f),new Color(.08f,.34f,.32f),new Color(.38f,.18f,.18f)};
        return colors[wallpaper % colors.Length];
    }

    void ShowSettings()
    {
        Clear(); Panel(root.transform,Background(),Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
        Label(root.transform,"Settings",36,new Vector2(.5f,.88f),new Vector2(500,60));
        Button(root.transform,"Device: " + new[]{"Pro Max","Futuristic","Duo"}[device],new Vector2(.5f,.72f),new Vector2(360,58),()=>{device=(device+1)%3;PlayerPrefs.SetInt(DeviceKey,device);ShowSettings();});
        Button(root.transform,"Theme: " + new[]{"Realistic","Glass","Mixed"}[theme],new Vector2(.5f,.61f),new Vector2(360,58),()=>{theme=(theme+1)%3;PlayerPrefs.SetInt(ThemeKey,theme);ShowSettings();});
        Button(root.transform,"Change wallpaper",new Vector2(.5f,.50f),new Vector2(360,58),()=>{wallpaper=(wallpaper+1)%4;PlayerPrefs.SetInt(WallpaperKey,wallpaper);ShowSettings();});
        Button(root.transform,"Back to Home",new Vector2(.5f,.32f),new Vector2(260,55),ShowHome);
    }

    void ShowStore()
    {
        Clear(); Panel(root.transform,Background(),Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
        Label(root.transform,"Virtual App Store",34,new Vector2(.5f,.88f),new Vector2(600,60));
        string[] names={"Video","Photo sharing","Short videos","Web browser","Notes","Calculator"};
        for(int i=0;i<names.Length;i++){int j=i;Button(root.transform,"Get  •  "+names[i],new Vector2(.5f,.70f-i*.09f),new Vector2(360,52),()=>ShowMessage(names[j]+" added to your simulator library (prototype).",ShowStore));}
        Button(root.transform,"Home",new Vector2(.5f,.08f),new Vector2(220,50),ShowHome);
    }

    void ShowMessages()
    {
        Clear(); Panel(root.transform,Background(),Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
        Label(root.transform,"Messages • Local demo",32,new Vector2(.5f,.87f),new Vector2(600,55));
        Input(root.transform,"Write a message",new Vector2(.5f,.57f),out InputField msg);
        Button(root.transform,"Send demo message",new Vector2(.5f,.47f),new Vector2(280,55),()=>ShowMessage("Message saved in this demo session: "+msg.text,ShowMessages));
        Label(root.transform,"Online chat between devices needs a hosted backend.",15,new Vector2(.5f,.34f),new Vector2(700,40));
        Button(root.transform,"Home",new Vector2(.5f,.12f),new Vector2(220,50),ShowHome);
    }

    void ShowPhotos(){ShowMessage("Photos library prototype. Wallpaper selection is available in Settings.",ShowHome);}
    void ShowSafari(){ShowMessage("Opening a web experience in your default browser.",ShowHome);Application.OpenURL("https://www.example.com");}
    void ShowMusic(){ShowMessage("Music player prototype is coming soon.",ShowHome);}

    void ShowMessage(string message, Action back)
    {
        Clear(); Panel(root.transform,Background(),Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
        Label(root.transform,message,22,new Vector2(.5f,.57f),new Vector2(760,120));
        Button(root.transform,"Continue",new Vector2(.5f,.40f),new Vector2(220,54),back);
    }

    GameObject Panel(Transform parent, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 size, Vector2 position)
    {
        var go=new GameObject("Panel",typeof(RectTransform),typeof(Image));
        go.transform.SetParent(parent,false);
        var rt=go.GetComponent<RectTransform>(); rt.anchorMin=anchorMin;rt.anchorMax=anchorMax;rt.sizeDelta=size;rt.anchoredPosition=position;
        go.GetComponent<Image>().color=color; return go;
    }

    void Label(Transform parent,string value,int size,Vector2 anchor,Vector2 dimensions)
    {
        var go=new GameObject("Label",typeof(RectTransform),typeof(Text));
        go.transform.SetParent(parent,false);var rt=go.GetComponent<RectTransform>();rt.anchorMin=anchor;rt.anchorMax=anchor;rt.sizeDelta=dimensions;
        var t=go.GetComponent<Text>();t.font=font;t.text=value;t.fontSize=size;t.alignment=TextAnchor.MiddleCenter;t.color=Color.white;t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Overflow;
    }

    void Button(Transform parent,string value,Vector2 anchor,Vector2 dimensions,UnityEngine.Events.UnityAction action)
    {
        var go=new GameObject("Button",typeof(RectTransform),typeof(Image),typeof(Button));
        go.transform.SetParent(parent,false);var rt=go.GetComponent<RectTransform>();rt.anchorMin=anchor;rt.anchorMax=anchor;rt.sizeDelta=dimensions;
        go.GetComponent<Image>().color=new Color(.20f,.42f,.78f,.96f);
        var b=go.GetComponent<Button>();b.onClick.AddListener(action);
        var textGo=new GameObject("Text",typeof(RectTransform),typeof(Text));textGo.transform.SetParent(go.transform,false);Stretch(textGo.GetComponent<RectTransform>());
        var t=textGo.GetComponent<Text>();t.font=font;t.text=value;t.fontSize=17;t.alignment=TextAnchor.MiddleCenter;t.color=Color.white;
    }

    void Input(Transform parent,string placeholder,Vector2 anchor,out InputField field,bool password=false)
    {
        var go=new GameObject("Input",typeof(RectTransform),typeof(Image),typeof(InputField));go.transform.SetParent(parent,false);
        var rt=go.GetComponent<RectTransform>();rt.anchorMin=anchor;rt.anchorMax=anchor;rt.sizeDelta=new Vector2(420,52);
        go.GetComponent<Image>().color=new Color(.92f,.94f,.98f);
        var textGo=new GameObject("Text",typeof(RectTransform),typeof(Text));textGo.transform.SetParent(go.transform,false);Stretch(textGo.GetComponent<RectTransform>());
        var txt=textGo.GetComponent<Text>();txt.font=font;txt.fontSize=18;txt.color=Color.black;txt.supportRichText=false;
        field=go.GetComponent<InputField>();field.textComponent=txt;field.contentType=password?InputField.ContentType.Password:InputField.ContentType.Standard;
        field.targetGraphic=go.GetComponent<Image>();
        var ph=new GameObject("Placeholder",typeof(RectTransform),typeof(Text));ph.transform.SetParent(go.transform,false);Stretch(ph.GetComponent<RectTransform>());
        var p=ph.GetComponent<Text>();p.font=font;p.text=placeholder;p.fontSize=16;p.color=new Color(.35f,.38f,.42f);p.alignment=TextAnchor.MiddleCenter;field.placeholder=p;
    }

    void Stretch(RectTransform rt){rt.anchorMin=Vector2.zero;rt.anchorMax=Vector2.one;rt.offsetMin=Vector2.zero;rt.offsetMax=Vector2.zero;}
}
