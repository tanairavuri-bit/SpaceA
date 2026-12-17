using UnityEngine;

[ExecuteAlways]
public class SpaceBackgroundController : MonoBehaviour
{
    [Header("Replace this image in the Inspector to customize the windshield.")]
    public Texture2D backgroundTexture;
    [Range(0.5f,2f)] public float imageScale = 1f;
    public Color tint = Color.white;
    public float distance = 75f;
    Renderer quadRenderer;
    void OnEnable(){if(backgroundTexture==null)backgroundTexture=Resources.Load<Texture2D>("DefaultNebula");Create();Apply();}
    void OnValidate(){if(quadRenderer==null)Create();Apply();}
    void Create()
    {
        var q=transform.Find("Replaceable Space Image");
        if(q==null){var go=GameObject.CreatePrimitive(PrimitiveType.Quad);go.name="Replaceable Space Image";go.transform.SetParent(transform,false);q=go.transform;DestroyImmediate(go.GetComponent<Collider>());}
        q.localPosition=new Vector3(0,0,distance);q.localRotation=Quaternion.Euler(0,180,0);q.localScale=new Vector3(70*imageScale,39.375f*imageScale,1);
        quadRenderer=q.GetComponent<Renderer>();quadRenderer.sharedMaterial=new Material(Shader.Find("Unlit/Texture"));
    }
    void Apply(){if(quadRenderer!=null){quadRenderer.sharedMaterial.mainTexture=backgroundTexture;quadRenderer.sharedMaterial.color=tint;}}
}
