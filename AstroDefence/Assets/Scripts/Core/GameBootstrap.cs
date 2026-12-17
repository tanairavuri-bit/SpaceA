using UnityEngine;
using UnityEngine.SceneManagement;
public class GameBootstrap : MonoBehaviour
{
    void Start()
    {
        Application.targetFrameRate=60;
        var cam=Camera.main;if(cam==null){var cg=new GameObject("Cockpit Camera");cam=cg.AddComponent<Camera>();cg.tag="MainCamera";}
        cam.transform.position=Vector3.zero;cam.transform.rotation=Quaternion.identity;cam.fieldOfView=60;cam.farClipPlane=120;cam.backgroundColor=new Color(.008f,.012f,.06f);
        var bg=new GameObject("Space Background Controller");bg.AddComponent<SpaceBackgroundController>();
        CreateStars();
        CreateCockpit();
        var healthGo=new GameObject("Player Health");var health=healthGo.AddComponent<PlayerHealth>();
        var spawnerGo=new GameObject("Asteroid Spawner");var spawner=spawnerGo.AddComponent<AsteroidSpawner>();
        var gmGo=new GameObject("Game Manager");var gm=gmGo.AddComponent<GameManager>();gm.health=health;gm.spawner=spawner;
        var weaponGo=new GameObject("Distributed Keyboard Cannons");var weapon=weaponGo.AddComponent<WeaponController>();weapon.playerCamera=cam;
        var ui=new GameObject("Game HUD");ui.AddComponent<GameUI>();
        spawner.Spawned+=a=>{a.OnDestroyed+=null;};
    }
    void CreateStars()
    {
        var parent=new GameObject("Starfield");
        for(int i=0;i<240;i++){var s=GameObject.CreatePrimitive(PrimitiveType.Sphere);s.name="Star";s.transform.SetParent(parent.transform);s.transform.position=new Vector3(Random.Range(-30f,30f),Random.Range(-17f,17f),Random.Range(25f,95f));float z=Random.Range(.035f,.11f);s.transform.localScale=Vector3.one*z;var r=s.GetComponent<Renderer>();r.material=new Material(Shader.Find("Unlit/Color"));r.material.color=Color.Lerp(new Color(.15f,.5f,1f),Color.white,Random.value);Destroy(s.GetComponent<Collider>());}
    }
    void CreateCockpit()
    {
        var mat=new Material(Shader.Find("Standard"));mat.color=new Color(.015f,.035f,.09f);
        MakeBar("Left Cockpit Frame",new Vector3(-2.72f,0,2.8f),new Vector3(.28f,3.3f,1.2f),mat);
        MakeBar("Right Cockpit Frame",new Vector3(2.72f,0,2.8f),new Vector3(.28f,3.3f,1.2f),mat);
        MakeBar("Upper Cockpit Frame",new Vector3(0,1.62f,2.8f),new Vector3(5.5f,.22f,1.2f),mat);
        MakeBar("Lower Dashboard",new Vector3(0,-1.48f,2.4f),new Vector3(5.5f,.48f,1.4f),mat);
        var cyan=new Material(Shader.Find("Unlit/Color"));cyan.color=new Color(.05f,.75f,1f);
        MakeBar("Dashboard Glow",new Vector3(0,-1.22f,1.65f),new Vector3(4.5f,.035f,.05f),cyan);
    }
    void MakeBar(string n,Vector3 pos,Vector3 scale,Material m){var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=n;o.transform.position=pos;o.transform.localScale=scale;o.GetComponent<Renderer>().material=m;}
}
