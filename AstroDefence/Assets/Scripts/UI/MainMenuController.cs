using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenuController : MonoBehaviour
{
    bool help=false,settings=false;
    GUIStyle heading,sub,btn;
    void OnGUI()
    {
        if(heading==null){heading=new GUIStyle(GUI.skin.label){fontSize=42,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter,normal={textColor=new Color(.35f,.9f,1f)}};sub=new GUIStyle(GUI.skin.label){fontSize=18,alignment=TextAnchor.MiddleCenter,normal={textColor=Color.white}};btn=new GUIStyle(GUI.skin.button){fontSize=20,fontStyle=FontStyle.Bold};}
        float w=Screen.width,h=Screen.height;GUI.color=new Color(.005f,.01f,.07f,.9f);GUI.DrawTexture(new Rect(0,0,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
        GUI.Label(new Rect(w/2-380,h*.17f,760,70),"ASTEROID DEFENCE",heading);
        GUI.Label(new Rect(w/2-350,h*.17f+65,700,38),"KEYBOARD WARFARE  //  DEFEND YOUR SHIP",sub);
        if(help){GUI.Label(new Rect(w/2-300,h*.34f,600,120),"YOUR KEYBOARD IS THE WINDSHIELD.\nEach asteroid travels down one keyboard-key lane.\nPress the matching physical key to fire a bright bolt down that lane.\nHit an asteroid to destroy it and earn points.",sub);if(GUI.Button(new Rect(w/2-110,h*.62f,220,44),"BACK",btn))help=false;return;}
        if(settings){GUI.Label(new Rect(w/2-300,h*.38f,600,80),"PC PRESET: 1920 × 1080 • 16:9\nFullscreen • 60 FPS target • Standard QWERTY layout",sub);if(GUI.Button(new Rect(w/2-110,h*.62f,220,44),"BACK",btn))settings=false;return;}
        if(GUI.Button(new Rect(w/2-140,h*.40f,280,54),"PLAY",btn))SceneManager.LoadScene("GameScene");
        if(GUI.Button(new Rect(w/2-140,h*.49f,280,46),"HOW TO PLAY",btn))help=true;
        if(GUI.Button(new Rect(w/2-140,h*.57f,280,46),"SETTINGS",btn))settings=true;
        if(GUI.Button(new Rect(w/2-140,h*.65f,280,46),"QUIT",btn))Application.Quit();
        GUI.Label(new Rect(w/2-300,h*.84f,600,30),"A SPATIAL SHOOTER • ONE KEYBOARD • ENDLESS ASTEROIDS",sub);
    }
}
