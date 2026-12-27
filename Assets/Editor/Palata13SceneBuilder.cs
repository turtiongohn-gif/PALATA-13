#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Palata13SceneBuilder
{
    [MenuItem("Tools/PALATA 13/Build Complete Mobile Prototype")]
    public static void Build()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientLight = new Color(.10f, .11f, .13f);
        RenderSettings.fog = true; RenderSettings.fogColor = new Color(.09f, .10f, .12f);
        RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogStartDistance = 10f; RenderSettings.fogEndDistance = 48f;

        Material floor = Mat(new Color(.16f,.17f,.17f));
        Material wall = Mat(new Color(.24f,.25f,.25f));
        Material dark = Mat(new Color(.035f,.04f,.045f));
        Material rust = Mat(new Color(.19f,.12f,.10f));

        // Five connected greybox zones along one explorable corridor.
        CreateBlock("Hospital Floor", new Vector3(0,-.2f,32), new Vector3(7,.4f,72), floor);
        CreateBlock("Left Corridor Wall", new Vector3(-3.6f,1.7f,32), new Vector3(.35f,3.4f,72), wall);
        CreateBlock("Right Corridor Wall", new Vector3(3.6f,1.7f,32), new Vector3(.35f,3.4f,72), wall);
        CreateBlock("Ceiling", new Vector3(0,3.5f,32), new Vector3(7.2f,.25f,72), dark);
        for (int z=4; z<=64; z+=12)
        {
            GameObject lamp = new GameObject("Cold ceiling light"); lamp.transform.position = new Vector3(0,3.0f,z);
            Light l=lamp.AddComponent<Light>(); l.type=LightType.Point; l.range=10; l.intensity=.8f; l.color=new Color(.65f,.75f,.82f);
        }
        // Side-room recesses and visual landmarks.
        CreateBlock("Ward 12 door", new Vector3(-3.25f,1.2f,5), new Vector3(.18f,2.4f,1.8f), rust);
        CreateBlock("Archive door", new Vector3(3.25f,1.2f,29), new Vector3(.18f,2.4f,1.8f), rust);
        CreateBlock("Nurse station window", new Vector3(-3.38f,1.8f,43), new Vector3(.08f,1.2f,3.2f), dark);

        GameObject player = new GameObject("Player"); player.tag="Player"; player.transform.position=new Vector3(0,0.1f,0);
        CharacterController cc=player.AddComponent<CharacterController>(); cc.height=1.8f; cc.radius=.32f; cc.center=new Vector3(0,.9f,0);
        Camera cam=new GameObject("Main Camera").AddComponent<Camera>(); cam.tag="MainCamera"; cam.transform.SetParent(player.transform,false);
        cam.transform.localPosition=new Vector3(0,.65f,0); cam.fieldOfView=72; cam.backgroundColor=new Color(.025f,.03f,.035f);
        Light torch=new GameObject("Handheld Flashlight").AddComponent<Light>(); torch.type=LightType.Spot; torch.range=17; torch.spotAngle=62; torch.intensity=3.0f; torch.transform.SetParent(cam.transform,false); torch.transform.localPosition=new Vector3(.12f,-.08f,.18f);
        FlashlightBattery battery=player.AddComponent<FlashlightBattery>();
        FirstPersonController controller=player.AddComponent<FirstPersonController>();
        PlayerInteractor interactor=player.AddComponent<PlayerInteractor>();
        player.AddComponent<AdaptiveMobileQuality>();

        // UI and input event system.
        if (!Object.FindObjectOfType<EventSystem>()) new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
        GameObject canvasGO=new GameObject("Mobile HUD",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        Canvas canvas=canvasGO.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler=canvasGO.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1080,1920); scaler.matchWidthOrHeight=.5f;

        // Right-side look region sits behind action buttons.
        Image lookImg=MakeImage("Look Area",canvasGO.transform,new Color(1,1,1,.005f),new Vector2(.42f,.08f),new Vector2(1f,.92f));
        lookImg.raycastTarget=true; MobileLookArea look=lookImg.gameObject.AddComponent<MobileLookArea>();
        MobileJoystick joystick=CreateJoystick(canvasGO.transform);
        SetPrivate(controller,"playerCamera",cam); SetPrivate(controller,"joystick",joystick); SetPrivate(controller,"lookArea",look);
        SetPrivate(interactor,"viewCamera",cam);

        MobileInputFrameReset input=canvasGO.AddComponent<MobileInputFrameReset>();
        CreateButton(canvasGO.transform,"БЕГ",new Vector2(.82f,.34f),new Vector2(.96f,.42f),new Color(.2f,.24f,.27f),null,controller,MobileHoldButton.HoldAction.Run);
        CreateButton(canvasGO.transform,"ПРИСЕСТЬ",new Vector2(.82f,.23f),new Vector2(.96f,.31f),new Color(.2f,.24f,.27f),null,controller,MobileHoldButton.HoldAction.Crouch);
        CreateButton(canvasGO.transform,"ДЕЙСТВИЕ",new Vector2(.82f,.47f),new Vector2(.97f,.56f),new Color(.32f,.28f,.22f),input, null,MobileHoldButton.HoldAction.Run);
        Button flashButton=CreateButton(canvasGO.transform,"СВЕТ",new Vector2(.82f,.12f),new Vector2(.96f,.20f),new Color(.25f,.29f,.32f),null,null,MobileHoldButton.HoldAction.Run);
        flashButton.onClick.AddListener(battery.Toggle);
        Text prompt=CreateText("Interaction Prompt",canvasGO.transform,"",24,TextAnchor.MiddleCenter);
        RectTransform pr=prompt.rectTransform; pr.anchorMin=new Vector2(.25f,.57f); pr.anchorMax=new Vector2(.75f,.65f); pr.offsetMin=Vector2.zero; pr.offsetMax=Vector2.zero;
        SetPrivate(interactor,"promptText",prompt);

        InventorySystem inventory=player.AddComponent<InventorySystem>();
        GameObject inventoryPanel=MakePanel("Inventory Panel",canvasGO.transform,new Vector2(.18f,.24f),new Vector2(.82f,.76f),new Color(.025f,.03f,.04f,.96f));
        Text invTitle=CreateText("Inventory Title",inventoryPanel.transform,"ИНВЕНТАРЬ",32,TextAnchor.MiddleCenter);
        RectTransform itr=invTitle.rectTransform; itr.anchorMin=new Vector2(0, .82f); itr.anchorMax=new Vector2(1,1); itr.offsetMin=Vector2.zero; itr.offsetMax=Vector2.zero;
        GameObject slots=new GameObject("Slots",typeof(RectTransform),typeof(VerticalLayoutGroup)); slots.transform.SetParent(inventoryPanel.transform,false);
        RectTransform sr=slots.GetComponent<RectTransform>(); sr.anchorMin=new Vector2(.08f,.12f); sr.anchorMax=new Vector2(.92f,.82f); sr.offsetMin=Vector2.zero; sr.offsetMax=Vector2.zero;
        VerticalLayoutGroup vlg=slots.GetComponent<VerticalLayoutGroup>(); vlg.spacing=10; vlg.childForceExpandHeight=false;
        GameObject slotPrefab=new GameObject("Inventory Slot Template",typeof(RectTransform),typeof(Image),typeof(Button)); slotPrefab.GetComponent<Image>().color=new Color(.17f,.19f,.21f);
        Text slotText=CreateText("Slot Label",slotPrefab.transform,"Предмет",22,TextAnchor.MiddleLeft);
        RectTransform str=slotText.rectTransform; str.anchorMin=Vector2.zero; str.anchorMax=Vector2.one; str.offsetMin=new Vector2(18,4); str.offsetMax=new Vector2(-12,-4);
        SetPrivate(inventory,"inventoryPanel",inventoryPanel); SetPrivate(inventory,"slotRoot",slots.transform); SetPrivate(inventory,"slotPrefab",slotPrefab);
        inventoryPanel.SetActive(false);
        CreateButton(canvasGO.transform,"СУМКА",new Vector2(.03f,.88f),new Vector2(.19f,.96f),new Color(.2f,.24f,.27f),inventory,null,MobileHoldButton.HoldAction.Run);

        // Narrative overlay and two authored story paths.
        GameObject storyPanel=MakePanel("Story Panel",canvasGO.transform,new Vector2(.12f,.70f),new Vector2(.88f,.91f),new Color(.015f,.02f,.025f,.92f));
        Text storyTitle=CreateText("Story Title",storyPanel.transform,"",28,TextAnchor.MiddleCenter);
        RectTransform st=storyTitle.rectTransform; st.anchorMin=new Vector2(.04f,.65f); st.anchorMax=new Vector2(.96f,.95f); st.offsetMin=Vector2.zero; st.offsetMax=Vector2.zero;
        Text storyBody=CreateText("Story Body",storyPanel.transform,"",21,TextAnchor.MiddleCenter);
        RectTransform sb=storyBody.rectTransform; sb.anchorMin=new Vector2(.06f,.08f); sb.anchorMax=new Vector2(.94f,.68f); sb.offsetMin=Vector2.zero; sb.offsetMax=Vector2.zero;
        StoryManager story=canvasGO.AddComponent<StoryManager>(); SetPrivate(story,"panel",storyPanel); SetPrivate(story,"titleLabel",storyTitle); SetPrivate(story,"bodyLabel",storyBody);
        StoryBeatData[] patient=CreateStoryAssets("Assets/Story/Patient",new string[]{"ПРОБУЖДЕНИЕ","ПОВТОРНОЕ ПОСТУПЛЕНИЕ","ПАЛАТА №13","ПОСЛЕДНЯЯ ЗАПИСЬ","ВЫХОД"},new string[]{"Ты приходишь в себя на холодной койке. На браслете написано: Пациент №013. Повторное поступление.","В журнале указано, что ты уже покидал больницу. Дата последней попытки — завтра.","За дверью палаты №13 кто-то повторяет твой голос. На двери свежие царапины изнутри.","Запись утверждает: пациент 013 не должен помнить предыдущие циклы. Ты помнишь.","Шлюз открыт. Но за дверью снова тот же коридор. Выход ли это?"});
        StoryBeatData[] nurse=CreateStoryAssets("Assets/Story/Nurse",new string[]{"НОЧНАЯ СМЕНА","НЕ ОТКРЫВАЙТЕ 13-Ю","ЗАПИСЬ ЕЛЕНЫ","ПРОТОКОЛ","ПОСЛЕДНЕЕ СООБЩЕНИЕ"},new string[]{"Меня зовут Елена. Я дежурю одна. В списке пациентов появилась палата, которой нет на плане.","Мне приказали не открывать палату №13, даже если пациент будет звать меня по имени.","Я спрятала ключ в архиве. Пациент 013 не опасен. Опасно то, что приходит за ним.","Каждую ночь журнал смены переписывается. Моё имя исчезает из него строчка за строчкой.","Если ты слышишь эту запись, не верь табло выхода. Я тоже думала, что нашла дверь наружу."});
        SetPrivate(story,"patientStory",patient); SetPrivate(story,"nurseStory",nurse); storyPanel.SetActive(false);

        // Five location progression triggers.
        string[] names={"Палата №12","Главный коридор","Архив","Пост медсестры","Палата №13 и шлюз"};
        for(int i=0;i<5;i++)
        {
            GameObject zone=new GameObject("Location "+(i+1)+" - "+names[i]); zone.transform.position=new Vector3(0,1,4+i*14);
            BoxCollider trigger=zone.AddComponent<BoxCollider>(); trigger.isTrigger=true; trigger.size=new Vector3(6,3,10);
            LocationTrigger lt=zone.AddComponent<LocationTrigger>(); SetPrivate(lt,"locationId","zone_"+(i+1)); SetPrivate(lt,"locationTitle",names[i]); SetPrivate(lt,"arrivalText","Новая зона исследована."); SetPrivate(lt,"story",story); SetPrivate(lt,"advancePatientStory",true);
        }
        // Nurse storyline is revealed by a readable note in the nurse station.
        GameObject nurseNote=GameObject.CreatePrimitive(PrimitiveType.Cube); nurseNote.name="Елена — аудиозапись"; nurseNote.transform.position=new Vector3(-2.2f,1.1f,45); nurseNote.transform.localScale=new Vector3(.35f,.04f,.25f);
        ReadableNote note=nurseNote.AddComponent<ReadableNote>(); SetPrivate(note,"noteText","АУДИОЗАПИСЬ ЕЛЕНЫ: Я спрятала ключ в архиве. Если пациент 013 найдёт его, не позволяйте ему открывать дверь в конце коридора."); SetPrivate(note,"storyManager",story); SetPrivate(note,"revealNurseStory",true);
        // Inventory key and locked final door.
        InventoryItem key=CreateKeyAsset();
        GameObject pickup=GameObject.CreatePrimitive(PrimitiveType.Cube); pickup.name="Rusty Ward 13 Key"; pickup.transform.position=new Vector3(2.1f,.35f,31); pickup.transform.localScale=new Vector3(.22f,.06f,.08f);
        InventoryPickup ip=pickup.AddComponent<InventoryPickup>(); SetPrivate(ip,"item",key); SetPrivate(ip,"inventory",inventory);
        GameObject finalDoor=GameObject.CreatePrimitive(PrimitiveType.Cube); finalDoor.name="Locked Ward 13 Door"; finalDoor.transform.position=new Vector3(0,1.35f,63); finalDoor.transform.localScale=new Vector3(2.1f,2.7f,.2f);
        KeyLockedDoor kd=finalDoor.AddComponent<KeyLockedDoor>(); SetPrivate(kd,"inventory",inventory); SetPrivate(kd,"requiredKeyId","ward13_key");

        // Several visual/audio-ready scare triggers. Overlay is a text silhouette placeholder.
        GameObject scareOverlay=MakePanel("Scare Overlay",canvasGO.transform,Vector2.zero,Vector2.one,new Color(.015f,.005f,.008f,.94f));
        Text scareText=CreateText("Scare Silhouette",scareOverlay.transform,"ОН ЗДЕСЬ",64,TextAnchor.MiddleCenter);
        RectTransform scr=scareText.rectTransform; scr.anchorMin=new Vector2(.1f,.3f); scr.anchorMax=new Vector2(.9f,.7f); scr.offsetMin=Vector2.zero; scr.offsetMax=Vector2.zero;
        scareOverlay.SetActive(false);
        for(int i=0;i<3;i++)
        {
            GameObject scare=new GameObject("Scare Trigger "+(i+1)); scare.transform.position=new Vector3(0,1,17+i*18);
            BoxCollider bc=scare.AddComponent<BoxCollider>(); bc.isTrigger=true; bc.size=new Vector3(5,3,3);
            ScreamerTrigger stg=scare.AddComponent<ScreamerTrigger>(); SetPrivate(stg,"scareImage",scareOverlay); SetPrivate(stg,"scareLabel",scareText); SetPrivate(stg,"oneShot",true);
            string[] scareLines={"НЕ ОБОРАЧИВАЙСЯ","ТЫ УЖЕ БЫЛ ЗДЕСЬ","ПАЦИЕНТ 013"}; SetPrivate(stg,"scareMessage",scareLines[i]);
        }
        GameObject janitor=GameObject.CreatePrimitive(PrimitiveType.Capsule); janitor.name="THE ORDERLY - greybox silhouette"; janitor.transform.position=new Vector3(.4f,1.1f,58); janitor.transform.localScale=new Vector3(.62f,1.1f,.62f); janitor.GetComponent<Renderer>().sharedMaterial=dark;

        GameObject splash=new GameObject("ZOLOVMI Studio Splash"); splash.AddComponent<StudioSplash>();
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/Scene01_Awakening.unity",true)};
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/Scene01_Awakening.unity");
        AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        Debug.Log("PALATA 13: mobile greybox prototype built. Replace placeholder art/audio and test controls on device.");
    }

    private static Material Mat(Color c)
    {
        Shader s=Shader.Find("Universal Render Pipeline/Lit"); if(s==null)s=Shader.Find("Standard");
        Material m=new Material(s); m.color=c; return m;
    }
    private static void CreateBlock(string n,Vector3 p,Vector3 scale,Material m)
    {
        GameObject g=GameObject.CreatePrimitive(PrimitiveType.Cube); g.name=n; g.transform.position=p; g.transform.localScale=scale; g.GetComponent<Renderer>().sharedMaterial=m;
    }
    private static Image MakeImage(string n,Transform parent,Color color,Vector2 min,Vector2 max)
    {
        GameObject g=new GameObject(n,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image)); g.transform.SetParent(parent,false);
        Image image=g.GetComponent<Image>(); image.color=color; RectTransform r=image.rectTransform; r.anchorMin=min; r.anchorMax=max; r.offsetMin=Vector2.zero; r.offsetMax=Vector2.zero; return image;
    }
    private static GameObject MakePanel(string n,Transform parent,Vector2 min,Vector2 max,Color color)
    {
        Image i=MakeImage(n,parent,color,min,max); return i.gameObject;
    }
    private static Text CreateText(string n,Transform parent,string value,int size,TextAnchor anchor)
    {
        GameObject g=new GameObject(n,typeof(RectTransform),typeof(CanvasRenderer),typeof(Text)); g.transform.SetParent(parent,false);
        Text t=g.GetComponent<Text>(); t.text=value; t.font=Resources.GetBuiltinResource<Font>("Arial.ttf"); t.fontSize=size; t.color=Color.white; t.alignment=anchor; t.horizontalOverflow=HorizontalWrapMode.Wrap; t.verticalOverflow=VerticalWrapMode.Overflow; return t;
    }
    private static Button CreateButton(Transform parent,string label,Vector2 min,Vector2 max,Color color,object target,FirstPersonController player,MobileHoldButton.HoldAction hold)
    {
        Image image=MakeImage(label,parent,color,min,max); Button b=image.gameObject.AddComponent<Button>(); b.targetGraphic=image;
        Text t=CreateText("Label",image.transform,label,20,TextAnchor.MiddleCenter); RectTransform tr=t.rectTransform; tr.anchorMin=Vector2.zero; tr.anchorMax=Vector2.one; tr.offsetMin=Vector2.zero; tr.offsetMax=Vector2.zero;
        if(target is MobileInputFrameReset reset && label=="ДЕЙСТВИЕ") b.onClick.AddListener(reset.PressInteract);
        if(target is InventorySystem inv) b.onClick.AddListener(inv.ToggleInventory);
        if(player!=null)
        {
            MobileHoldButton h=image.gameObject.AddComponent<MobileHoldButton>();
            SetPrivate(h,"player",player); SetPrivate(h,"action",hold);
        }
        return b;
    }
    private static MobileJoystick CreateJoystick(Transform parent)
    {
        Image bg=MakeImage("Move Joystick",parent,new Color(.2f,.23f,.25f,.42f),new Vector2(.05f,.08f),new Vector2(.29f,.31f));
        Image handle=MakeImage("Joystick Handle",bg.transform,new Color(.72f,.75f,.76f,.7f),new Vector2(.3f,.3f),new Vector2(.7f,.7f));
        MobileJoystick j=bg.gameObject.AddComponent<MobileJoystick>(); SetPrivate(j,"background",bg.rectTransform); SetPrivate(j,"handle",handle.rectTransform); return j;
    }
    private static StoryBeatData[] CreateStoryAssets(string folder,string[] titles,string[] texts)
    {
        if(!AssetDatabase.IsValidFolder("Assets/Story")) AssetDatabase.CreateFolder("Assets","Story");
        string parent="Assets/Story"; string leaf=folder.Substring("Assets/Story/".Length);
        if(!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder(parent,leaf);
        List<StoryBeatData> result=new List<StoryBeatData>();
        for(int i=0;i<titles.Length;i++)
        {
            StoryBeatData beat=ScriptableObject.CreateInstance<StoryBeatData>(); beat.beatId=leaf.ToLower()+"_"+i; beat.title=titles[i]; beat.text=texts[i];
            string path=folder+"/Beat_"+(i+1)+".asset"; if (AssetDatabase.LoadAssetAtPath<StoryBeatData>(path)) AssetDatabase.DeleteAsset(path); AssetDatabase.CreateAsset(beat,path); result.Add(beat);
        }
        return result.ToArray();
    }
    private static InventoryItem CreateKeyAsset()
    {
        if(!AssetDatabase.IsValidFolder("Assets/Items")) AssetDatabase.CreateFolder("Assets","Items");
        InventoryItem item=ScriptableObject.CreateInstance<InventoryItem>(); item.itemId="ward13_key"; item.displayName="Ржавый ключ от палаты №13"; item.description="Ключ с биркой 013.";
        if (AssetDatabase.LoadAssetAtPath<InventoryItem>("Assets/Items/Ward13Key.asset")) AssetDatabase.DeleteAsset("Assets/Items/Ward13Key.asset");
        AssetDatabase.CreateAsset(item,"Assets/Items/Ward13Key.asset"); return item;
    }
    private static void SetPrivate(object obj,string field,object value)
    {
        if(obj==null)return; var f=obj.GetType().GetField(field,System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
        if(f!=null)f.SetValue(obj,value);
    }
}
#endif
