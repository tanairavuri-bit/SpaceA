using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// Maps physical US-QWERTY keyboard positions to normalized windshield coordinates.
public static class KeyboardSpatialMapper
{
    public struct KeyPoint { public KeyCode code; public string label; public Vector2 uv; }
    static readonly List<KeyPoint> points = Build();

    static List<KeyPoint> Build()
    {
        var p = new List<KeyPoint>();
        // Approximate key-centre positions in a standard staggered ANSI keyboard.
        AddRow(p, "1234567890", new KeyCode[]{KeyCode.Alpha1,KeyCode.Alpha2,KeyCode.Alpha3,KeyCode.Alpha4,KeyCode.Alpha5,KeyCode.Alpha6,KeyCode.Alpha7,KeyCode.Alpha8,KeyCode.Alpha9,KeyCode.Alpha0}, .04f,.96f,.92f);
        AddRow(p, "QWERTYUIOP", new KeyCode[]{KeyCode.Q,KeyCode.W,KeyCode.E,KeyCode.R,KeyCode.T,KeyCode.Y,KeyCode.U,KeyCode.I,KeyCode.O,KeyCode.P}, .07f,.93f,.74f);
        AddRow(p, "ASDFGHJKL", new KeyCode[]{KeyCode.A,KeyCode.S,KeyCode.D,KeyCode.F,KeyCode.G,KeyCode.H,KeyCode.J,KeyCode.K,KeyCode.L}, .10f,.90f,.56f);
        AddRow(p, "ZXCVBNM", new KeyCode[]{KeyCode.Z,KeyCode.X,KeyCode.C,KeyCode.V,KeyCode.B,KeyCode.N,KeyCode.M}, .18f,.82f,.38f);
        p.Add(new KeyPoint{code=KeyCode.Space,label="SPACE",uv=new Vector2(.5f,.15f)});
        p.Add(new KeyPoint{code=KeyCode.Tab,label="TAB",uv=new Vector2(.015f,.76f)});
        p.Add(new KeyPoint{code=KeyCode.CapsLock,label="CAPS",uv=new Vector2(.035f,.57f)});
        p.Add(new KeyPoint{code=KeyCode.LeftShift,label="SHIFT",uv=new Vector2(.09f,.38f)});
        p.Add(new KeyPoint{code=KeyCode.RightShift,label="SHIFT",uv=new Vector2(.91f,.38f)});
        p.Add(new KeyPoint{code=KeyCode.BackQuote,label="`",uv=new Vector2(.015f,.93f)});
        p.Add(new KeyPoint{code=KeyCode.Minus,label="-",uv=new Vector2(.965f,.93f)});
        p.Add(new KeyPoint{code=KeyCode.Equals,label="=",uv=new Vector2(.99f,.93f)});
        p.Add(new KeyPoint{code=KeyCode.LeftBracket,label="[",uv=new Vector2(.965f,.76f)});
        p.Add(new KeyPoint{code=KeyCode.RightBracket,label="]",uv=new Vector2(.99f,.76f)});
        p.Add(new KeyPoint{code=KeyCode.Semicolon,label=";",uv=new Vector2(.94f,.57f)});
        p.Add(new KeyPoint{code=KeyCode.Quote,label="'",uv=new Vector2(.975f,.57f)});
        p.Add(new KeyPoint{code=KeyCode.Comma,label=",",uv=new Vector2(.79f,.38f)});
        p.Add(new KeyPoint{code=KeyCode.Period,label=".",uv=new Vector2(.86f,.38f)});
        p.Add(new KeyPoint{code=KeyCode.Slash,label="/",uv=new Vector2(.93f,.38f)});
        return p;
    }
    static void AddRow(List<KeyPoint> p,string labels,KeyCode[] codes,float startX,float endX,float y)
    {
        for(int i=0;i<codes.Length;i++)
            p.Add(new KeyPoint{code=codes[i],label=labels[i].ToString(),uv=new Vector2(Mathf.Lerp(startX,endX,(i+.5f)/codes.Length),y)});
    }
    public static IReadOnlyList<KeyPoint> Keys => points;
    public static bool TryGet(KeyCode code,out Vector2 uv)
    {
        foreach(var k in points) if(k.code==code){uv=k.uv;return true;}
        uv=Vector2.zero;return false;
    }
    public static bool Pressed(KeyCode code)
    {
#if ENABLE_INPUT_SYSTEM
        if(Keyboard.current != null)
        {
            // Input System physical controls follow the US physical key positions.
            var key = Keyboard.current.FindKeyOnCurrentKeyboardLayout(code.ToString());
            if(key != null && key.wasPressedThisFrame) return true;
        }
#endif
        return Input.GetKeyDown(code);
    }
}
