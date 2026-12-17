using UnityEngine;
public class MenuBootstrap : MonoBehaviour
{
    void Start(){Application.targetFrameRate=60;var c=Camera.main;if(c==null){var g=new GameObject("Menu Camera");c=g.AddComponent<Camera>();c.tag="MainCamera";}c.transform.position=Vector3.zero;c.transform.rotation=Quaternion.identity;c.backgroundColor=new Color(.006f,.012f,.06f);c.clearFlags=CameraClearFlags.SolidColor;var ui=new GameObject("Main Menu UI");ui.AddComponent<MainMenuController>();for(int i=0;i<150;i++){var s=GameObject.CreatePrimitive(PrimitiveType.Sphere);s.transform.position=new Vector3(Random.Range(-35,35),Random.Range(-20,20),Random.Range(20,90));s.transform.localScale=Vector3.one*Random.Range(.03f,.1f);s.GetComponent<Renderer>().material=new Material(Shader.Find("Unlit/Color"));s.GetComponent<Renderer>().material.color=new Color(.2f,.7f,1f);Destroy(s.GetComponent<Collider>());}}
}
