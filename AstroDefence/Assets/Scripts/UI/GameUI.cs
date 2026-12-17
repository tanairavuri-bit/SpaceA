using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
public class GameUI : MonoBehaviour
{
    GUIStyle title,small,big,button,box;
    Dictionary<KeyCode,float> flashes=new Dictionary<KeyCode,float>();
    void Init(){if(title!=null)return;title=new GUIStyle(GUI.skin.label){fontSize=22,fontStyle=FontStyle.Bold,normal={textColor=new Color(.3f,.9f,1f)}};small=new GUIStyle(GUI.skin.label){fontSize=14,normal={textColor=Color.white}};big=new GUIStyle(GUI.skin.label){fontSize=34,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter,normal={textColor=Color.white}};button=new GUIStyle(GUI.skin.button){fontSize=16,fontStyle=FontStyle.Bold};box=new GUIStyle(GUI.skin.box){normal={textColor=Color.white}};}
    void OnGUI()
    {
        Init();var gm=GameManager.Instance;if(gm==null)return;float w=Screen.width,h=Screen.height;
        GUI.Label(new Rect(28,20,360,35),"ASTEROID DEFENCE // KEYBOARD WARFARE",title);
        GUI.Label(new Rect(30,62,180,25),"HULL INTEGRITY",small);GUI.Box(new Rect(30,88,220,15),"");GUI.color=new Color(.1f,.9f,1f);GUI.DrawTexture(new Rect(32,90,216*gm.health.Current/100f,11),Texture2D.whiteTexture);GUI.color=Color.white;
        GUI.Label(new Rect(w-260,22,230,28),"SCORE  "+gm.Score.ToString("000000"),title);
        GUI.Label(new Rect(w-260,55,220,24),"WAVE  "+gm.Wave+"     KILLS  "+gm.Kills,small);
        GUI.Label(new Rect(w-260,80,220,24),"SURVIVAL  "+gm.Survival.ToString("0")+"s",small);
        DrawKeyboard(w,h);
        GUI.Label(new Rect(30,h-44,500,25),"PRESS ANY KEY TO FIRE FROM ITS PHYSICAL POSITION  •  ESC PAUSE",small);
        if(gm.Paused||gm.GameOver)
        {
            GUI.color=new Color(.01f,.02f,.08f,.88f);GUI.DrawTexture(new Rect(0,0,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
            GUI.Label(new Rect(w/2-250,h/2-145,500,60),gm.GameOver?"SHIP DESTROYED":"PAUSED",big);
            if(gm.GameOver){GUI.Label(new Rect(w/2-180,h/2-85,360,30),"FINAL SCORE  "+gm.Score+"     KILLS  "+gm.Kills,big);GUI.Label(new Rect(w/2-100,h/2-42,200,25),"SURVIVED "+gm.Survival.ToString("0")+" SECONDS",small);}
            if(GUI.Button(new Rect(w/2-100,h/2+20,200,42),gm.GameOver?"RESTART":"RESUME",button)){if(gm.GameOver)gm.Restart();else gm.SetPaused(false);}
            if(GUI.Button(new Rect(w/2-100,h/2+72,200,38),"MAIN MENU",button))gm.MainMenu();
        }
    }
    void DrawKeyboard(float w,float h)
    {
        float kw=Mathf.Min(470,w*.36f),kh=115,x=w-kw-28,y=h-kh-66;GUI.color=new Color(.04f,.12f,.2f,.78f);GUI.Box(new Rect(x-8,y-8,kw+16,kh+16),"");GUI.color=Color.white;
        string[] rows={"1234567890","QWERTYUIOP","ASDFGHJKL","ZXCVBNM"};float[] offsets={0,12,24,55};
        for(int r=0;r<rows.Length;r++)for(int c=0;c<rows[r].Length;c++)
        {
            string label=rows[r][c].ToString();float cell=(kw-offsets[r]-12)/rows[r].Length;float bx=x+offsets[r]+c*cell,by=y+r*27;
            KeyCode key=KeyCode.None;
            if(r==0)key=(KeyCode)((int)KeyCode.Alpha1+c);
            else if(r==1)key=new KeyCode[]{KeyCode.Q,KeyCode.W,KeyCode.E,KeyCode.R,KeyCode.T,KeyCode.Y,KeyCode.U,KeyCode.I,KeyCode.O,KeyCode.P}[c];
            else if(r==2)key=new KeyCode[]{KeyCode.A,KeyCode.S,KeyCode.D,KeyCode.F,KeyCode.G,KeyCode.H,KeyCode.J,KeyCode.K,KeyCode.L}[c];
            else key=new KeyCode[]{KeyCode.Z,KeyCode.X,KeyCode.C,KeyCode.V,KeyCode.B,KeyCode.N,KeyCode.M}[c];
            GUI.color=Input.GetKey(key)?new Color(.05f,.85f,1f,1f):new Color(.04f,.22f,.32f,.95f);GUI.Box(new Rect(bx,by,cell-3,23),label);
        }
        GUI.color=Color.white;
    }
}
