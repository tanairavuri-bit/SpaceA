using UnityEngine;
public class PlayerHealth : MonoBehaviour
{
    public int maxHealth=100; public int Current {get;private set;}
    public System.Action<int> Changed; public System.Action Died;
    void Awake(){Current=maxHealth;}
    public void ResetHealth(){Current=maxHealth;Changed?.Invoke(Current);}
    public void Damage(int amount){if(Current<=0)return;Current=Mathf.Max(0,Current-amount);Changed?.Invoke(Current);if(Current==0)Died?.Invoke();}
}
