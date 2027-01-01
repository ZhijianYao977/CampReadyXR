using System;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit.UI;
using UnityEngine;
using UnityEngine.UI;

internal sealed class CampReadyView : IDisposable
{
    internal static readonly Color Ink = new Color32(237,246,247,255);
    internal static readonly Color Muted = new Color32(223,234,240,255);
    internal static readonly Color Accent = new Color32(101,230,242,255);
    internal static readonly Color Inside = new Color32(112,236,169,255);
    internal static readonly Color Near = new Color32(252,207,104,255);
    internal static readonly Color Beyond = new Color32(255,132,137,255);
    private static readonly Color Shell = new Color32(16,28,43,114);
    private static readonly Color ProductShell = new Color32(18,27,22,132);
    private static readonly Color ProductInk = new Color32(250,250,247,255);
    private static readonly Color ProductMuted = new Color32(224,226,221,255);
    private static readonly Color ProductUnavailable = new Color32(169,172,166,255);
    private const string CheckMark = "<sprite=0 tint=1>";

    private readonly CampReadyApp app;
    private readonly Canvas canvas;
    private readonly CanvasScaler scaler;
    private readonly TMP_FontAsset font;
    private readonly Material textMaterial;
    private readonly Sprite backdrop, productBackdrop, rounded, outline, campingIcon, toolsIcon;
    private readonly TMP_SpriteAsset statusIcons;
    private RectTransform panel;
    private bool spatial;
    private float width,height;

    internal Canvas Canvas => canvas;
    private bool IsProductPage => app.CurrentPage==CampReadyApp.Page.Product;
    private Color PageInk => IsProductPage?ProductInk:Ink;
    private Color PageMuted => IsProductPage?ProductMuted:Muted;

    internal CampReadyView(CampReadyApp app)
    {
        this.app=app;
        font=Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        textMaterial=new Material(font.material) {name="CampReady crisp text"};
        textMaterial.SetColor("_OutlineColor",new Color32(6,13,22,247));
        textMaterial.SetFloat("_FaceDilate",.08f);
        textMaterial.SetFloat("_OutlineWidth",.04f);
        textMaterial.EnableKeyword("OUTLINE_ON");
        backdrop=MakeShape("Soft panel backdrop",128,BackdropCoverage,Vector4.zero);
        productBackdrop=MakeShape("Soft product backdrop",128,
            p=>(byte)(BackdropCoverage(p)*Mathf.Lerp(.70f,1f,p.y)),Vector4.zero);
        rounded=MakeShape("Rounded UI swatches",128,RoundCoverage,Vector4.one*16,100);
        outline=MakeShape("Crisp rounded border",128,p=>{Vector2 q=new Vector2(Mathf.Abs(p.x-.5f),Mathf.Abs(p.y-.5f))-Vector2.one*.40f;float d=Vector2.Max(q,Vector2.zero).magnitude-.10f;return (byte)(255*(Mathf.Clamp01(.5f-d*128)-Mathf.Clamp01(.5f-(d+.012f)*128)));},Vector4.one*16,100);
        statusIcons=Resources.Load<TMP_SpriteAsset>("CampReady Status Icons");
        campingIcon=Icon("Mountains",new[]{
            new Vector2(.08f,.22f),new Vector2(.47f,.79f),new Vector2(.87f,.22f),
            new Vector2(.57f,.22f),new Vector2(.36f,.51f),new Vector2(.18f,.22f),new Vector2(.08f,.22f),
            new Vector2(.28f,.22f),new Vector2(.48f,.50f),new Vector2(.65f,.22f)});
        toolsIcon=Icon("Crossed poles",new[]{
            new Vector2(.15f,.15f),new Vector2(.75f,.75f),new Vector2(.86f,.76f),new Vector2(.85f,.86f),
            new Vector2(.73f,.84f),new Vector2(.72f,.73f),new Vector2(.83f,.83f),
            new Vector2(.66f,.66f),new Vector2(.19f,.17f),new Vector2(.18f,.27f),
            new Vector2(.11f,.19f),new Vector2(.15f,.15f)});
        var host=Box("CampReady Interface",null);
        host.SetParent(app.transform,false);
        canvas=host.gameObject.AddComponent<Canvas>();
        canvas.sortingOrder=70;
        scaler=host.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1280,720);
        scaler.matchWidthOrHeight=1;
        host.gameObject.AddComponent<TrackedDeviceGraphicRaycaster>();
        canvas.renderMode=RenderMode.WorldSpace;
        canvas.pixelPerfect=false;
    }

    internal void Present()
    {
        if(panel!=null){panel.gameObject.SetActive(false);UnityEngine.Object.Destroy(panel.gameObject);}
        width=app.CurrentPage==CampReadyApp.Page.Product?465f:428f;
        switch(app.CurrentPage)
        {
            case CampReadyApp.Page.Main: height=420;break;
            case CampReadyApp.Page.Product: height=550;break;
            default: height=455;break;
        }
        panel=Box(app.CurrentPage.ToString(),(RectTransform)canvas.transform);
        Fit();
        var shell=panel.gameObject.AddComponent<Image>();shell.sprite=outline;shell.type=Image.Type.Sliced;shell.color=new Color32(119,158,168,230);
        var fill=At(panel,"Panel fill",1.5f,1.5f,width-3,height-3).gameObject.AddComponent<Image>();fill.sprite=rounded;fill.type=Image.Type.Sliced;fill.color=new Color32(15,28,37,218);fill.raycastTarget=false;
        if(app.CurrentPage==CampReadyApp.Page.Main){Main();return;}
        string path=app.CurrentRoute==CampReadyApp.Route.Camping?"Camping Experience":"Product & Assembly";
        Label(panel,"Route",path,24,17,260,20,13,IsProductPage?ProductInk:Accent,true);
        ButtonAt("Switch Route",width-140,14,116,29,app.SwitchRoute);
        switch(app.CurrentPage)
        {
            case CampReadyApp.Page.Product: Product();break;
        }
        ButtonAt("Back",24,height-58,86,34,app.Back);
        ButtonAt("Main Menu",118,height-58,117,34,app.MainMenu);
        ButtonAt("Exit",width-88,height-58,64,34,app.Exit);
    }

    private void Fit()
    {
        if(!panel)return;
        var root=(RectTransform)canvas.transform;
        if(spatial)
        {
            panel.anchorMin=panel.anchorMax=new Vector2(.5f,.5f);
            panel.pivot=new Vector2(.5f,.5f);
            panel.anchoredPosition=Vector2.zero;
            root.sizeDelta=new Vector2(width,height);
        }
        else
        {
            panel.anchorMin=panel.anchorMax=new Vector2(0f,.5f);
            panel.pivot=new Vector2(0f,.5f);
            panel.anchoredPosition=new Vector2(22,0);
        }
        panel.sizeDelta=new Vector2(width,height);
    }

    internal void Layout(bool xr, Camera view, Pose pose){spatial=true;canvas.renderMode=RenderMode.WorldSpace;canvas.worldCamera=view;canvas.transform.localScale=Vector3.one*.002f;canvas.transform.SetPositionAndRotation(pose.position,pose.rotation);Fit();}
    private void Main()
    {
        Label(panel,"App title","CampReady XR",24,43,width-48,48,38,Ink,true);
        Label(panel,"Menu subtitle","Choose your experience",25,98,width-50,27,19,Muted);
        RouteCard(137,"Camping Experience","Explore the campsite and tent interior.",campingIcon,
            ()=>app.OpenRoute(CampReadyApp.Route.Camping),app.CurrentRoute==CampReadyApp.Route.Camping);
        RouteCard(221,"Product & Assembly","Handle components and practice a connection.",toolsIcon,
            ()=>app.OpenRoute(CampReadyApp.Route.Assembly),app.CurrentRoute==CampReadyApp.Route.Assembly);
        ButtonAt("Exit",24,324,78,35,app.Exit);

    }

    private void RouteCard(int y,string title,string hint,Sprite icon,Action click,bool selected)
    {
        var card=ButtonArea(title,24,y,width-48,73,click);
        var r=(RectTransform)card.transform;
        var pictogram=At(r,"Route icon",13,18,37,37).gameObject.AddComponent<Image>();
        pictogram.sprite=icon;pictogram.color=Ink;pictogram.raycastTarget=false;
        Label(r,"Card title",title,62,11,296,29,21,Ink,selected);
        Label(r,"Card subtitle",hint,63,38,293,25,14,Muted);
        Frame(card,selected);
        if(selected)SelectionMark(r,width-72,11,16,29,14);
    }

    private void Product()
    {
        Heading("Choose a tent","Select a model and its color.");
        float y=113;
        foreach (var product in app.Products)
        {
            if(product==null)continue;
            bool available=app.CanContinue(product);
            bool active=product==app.Selected;
            string name=string.IsNullOrEmpty(product.displayName)?"Second tent":product.displayName;
            Button card=ButtonArea(name,24,y,width-48,55,()=>app.Select(product));
            RectTransform r=(RectTransform)card.transform;
            var pic=At(r,"Thumbnail",12,9,37,37).gameObject.AddComponent<Image>();
            pic.sprite=product.thumbnail?product.thumbnail:campingIcon;
            Color cardColor=available?ProductInk:ProductUnavailable;
            pic.color=cardColor;pic.preserveAspect=true;pic.raycastTarget=false;
            Label(r,"Product name",name,61,8,207,39,20,cardColor,active&&available);
            Label(r,"Availability",available?(active?"SELECTED":"AVAILABLE"):(product.productReady?"UNAVAILABLE":"COMING SOON"),
                width-175,8,113,39,12,active?cardColor:available?ProductMuted:ProductUnavailable,true,TextAnchor.MiddleRight);
            card.interactable=available;Frame(card,active&&available);
            y+=63;
        }
        var selected=app.Selected;
        if(app.CanContinue(selected)&&selected.colorways.Length>0)
        {
            Label(panel,"Colors heading","Color",24,245,65,22,15,ProductInk,true);
            Label(panel,"Current color",app.CurrentColor?.label??"Not provided",92,245,300,22,15,ProductInk,true);
            int i=0;
            foreach (var color in selected.colorways)
            {
                float slot=(width-48)/Mathf.Max(1,selected.colorways.Length);
                bool active=color==app.CurrentColor;
                var swatch=ButtonArea(color.label,24+i*slot,274,slot-6,43,()=>app.ChooseColor(color.id));
                var r=(RectTransform)swatch.transform;
                RoundedSwatch(At(r,"Fabric sample",8,13,13,13),color.swatch);
                Label(r,"Finish",color.label,25,0,slot-29,43,12,active?ProductInk:ProductMuted,active);
                Frame(swatch,active);
                if(active)SelectionMark(r,8,13,13,13,11);
                i++;
            }
            Label(panel,"Details","Product information",24,330,width-48,28,16,ProductInk,true);
            int j=0;
            foreach (var info in selected.specifications)
            {
                if(j>=4)break;
                Label(panel,info.label,info.label,24,363+j*22,150,22,14,ProductMuted);
                Label(panel,info.label+" value",string.IsNullOrWhiteSpace(info.value)?"Not provided":info.value,
                    174,363+j*22,width-197,22,14,ProductInk);
                j++;
            }
        }
        ButtonAt("Continue",width-159,451,135,34,app.Continue,true).interactable=app.CanContinue(selected);
    }

    internal void ShowSelection(string message){foreach(var t in panel.GetComponentsInChildren<TextMeshProUGUI>())if(t.name=="Page subtitle")t.text=message;}
    private void Heading(string title,string subtitle)
    {
        Label(panel,"Page title",title,24,47,width-46,42,29,PageInk,true);
        Label(panel,"Page subtitle",subtitle,25,89,width-49,19,14,PageMuted);
    }

    private Button ButtonAt(string name,float x,float y,float w,float h,Action action,bool primary=false,bool selected=false)
    {
        var button=ButtonArea(name,x,y,w,h,action);
        var r=(RectTransform)button.transform;
        Label(r,"Label",name,5,0,w-10,h,w>180?16:14,PageInk,primary||selected,TextAnchor.MiddleCenter);
        Frame(button,primary||selected);
        if(selected)SelectionMark(r,1,0,13,h,12);
        return button;
    }

    private Button ButtonArea(string name,float x,float y,float w,float h,Action action)
    {
        RectTransform r=At(panel,name,x,y,w,h);
        var border=r.gameObject.AddComponent<Image>();border.sprite=outline;border.type=Image.Type.Sliced;border.color=new Color32(119,150,159,230);
        var inner=At(r,"Button fill",1.3f,1.3f,w-2.6f,h-2.6f).gameObject.AddComponent<Image>();inner.sprite=rounded;inner.type=Image.Type.Sliced;inner.raycastTarget=false;
        var button=r.gameObject.AddComponent<Button>();button.targetGraphic=inner;
        var frame=r.gameObject.AddComponent<CampReadyButtonFrame>();frame.border=border;
        button.colors=new ColorBlock{normalColor=new Color32(23,39,48,235),highlightedColor=new Color32(30,99,111,245),selectedColor=new Color32(30,99,111,245),pressedColor=new Color32(23,124,140,255),disabledColor=new Color32(38,45,49,220),colorMultiplier=1,fadeDuration=.10f};
        button.onClick.AddListener(()=>action());
        return button;
    }

    private void Frame(Button button,bool selected){var frame=button.GetComponent<CampReadyButtonFrame>();frame.selected=selected;frame.Refresh();if(selected){var c=button.colors;c.normalColor=new Color32(24,78,88,245);button.colors=c;}}
    private void SelectionMark(RectTransform parent,float x,float y,float w,float h,int size)
        => Label(parent,"Selection check",CheckMark,x,y,w,h,size,PageInk,false,TextAnchor.MiddleCenter);

    private TextMeshProUGUI Label(RectTransform parent,string name,string text,float x,float y,float w,float h,int size,Color color,
        bool bold=false,TextAnchor anchor=TextAnchor.MiddleLeft)
    {
        var label=At(parent,name,x,y,w,h).gameObject.AddComponent<TextMeshProUGUI>();
        label.font=font;
        label.fontSharedMaterial=textMaterial;
        label.spriteAsset=statusIcons;
        label.fontSize=size;
        label.fontStyle=bold?FontStyles.Bold:FontStyles.Normal;
        label.color=color;label.text=text;label.raycastTarget=false;
        label.alignment=anchor==TextAnchor.MiddleCenter?TextAlignmentOptions.Center:
            anchor==TextAnchor.MiddleRight?TextAlignmentOptions.Right:TextAlignmentOptions.Left;
        label.isOrthographic=true;
        label.enableWordWrapping=true;
        label.overflowMode=TextOverflowModes.Truncate;
        label.extraPadding=true;
        return label;
    }

    private static RectTransform Box(string name,Transform parent)
    {
        var box=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
        if(parent)box.SetParent(parent,false);
        return box;
    }

    private static RectTransform At(RectTransform parent,string name,float x,float y,float w,float h)
    {
        var box=Box(name,parent);
        box.anchorMin=box.anchorMax=new Vector2(0,1);
        box.pivot=new Vector2(0,1);
        box.anchoredPosition=new Vector2(x,-y);
        box.sizeDelta=new Vector2(w,h);
        return box;
    }

    private static Image HitArea(RectTransform rect)
    {
        var image=rect.gameObject.AddComponent<Image>();
        image.color=Color.clear;
        image.raycastTarget=true;
        // Keep the full rectangle available to both desktop and XR raycasters.
        image.canvasRenderer.cullTransparentMesh=false;
        return image;
    }

    private void RoundedSwatch(RectTransform rect,Color color)
    {
        var image=rect.gameObject.AddComponent<Image>();
        image.sprite=rounded;
        image.type=Image.Type.Sliced;image.pixelsPerUnitMultiplier=1.09f;
        image.color=color;image.raycastTarget=false;
    }

    private static byte BackdropCoverage(Vector2 position)
    {
        float x=Mathf.Min(position.x,1f-position.x);
        float y=Mathf.Min(position.y,1f-position.y);
        float fadeX=Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(.008f,.13f,x));
        float fadeY=Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(.008f,.14f,y));
        return (byte)(255*fadeX*fadeY);
    }

    private static byte RoundCoverage(Vector2 position)
    {
        Vector2 q=new Vector2(Mathf.Abs(position.x-.5f),Mathf.Abs(position.y-.5f))-Vector2.one*.40f;
        return (byte)(255*Mathf.Clamp01((.10f-Vector2.Max(q,Vector2.zero).magnitude)*128f+.5f));
    }

    private static Sprite Icon(string name,Vector2[] points)
    {
        return MakeShape(name,64,p=>{
            float best=1;
            for(int i=1;i<points.Length;i++)
            {
                Vector2 a=points[i-1],axis=points[i]-a;
                float t=Mathf.Clamp01(Vector2.Dot(p-a,axis)/axis.sqrMagnitude);
                best=Mathf.Min(best,Vector2.Distance(p,a+axis*t));
            }
            return (byte)(255*Mathf.Clamp01((.029f-best)*61f+.5f));
        },Vector4.zero);
    }

    private static Sprite MakeShape(string name,int size,Func<Vector2,byte> coverage,Vector4 border,float pixelsPerUnit=100)
    {
        var texture=new Texture2D(size,size,TextureFormat.RGBA32,false) {name=name, wrapMode=TextureWrapMode.Clamp};
        var pixels=new Color32[size*size];
        for(int y=0;y<size;y++)for(int x=0;x<size;x++)
            pixels[y*size+x]=new Color32(255,255,255,coverage(new Vector2((x+.5f)/size,(y+.5f)/size)));
        texture.SetPixels32(pixels);texture.Apply(false,true);
        return Sprite.Create(texture,new Rect(0,0,size,size),new Vector2(.5f,.5f),pixelsPerUnit,0,SpriteMeshType.FullRect,border);
    }

    public void Dispose()
    {
        UnityEngine.Object.Destroy(textMaterial);
        foreach(var sprite in new[]{backdrop,productBackdrop,rounded,outline,campingIcon,toolsIcon})
        {
            UnityEngine.Object.Destroy(sprite.texture);
            UnityEngine.Object.Destroy(sprite);
        }
    }
}
