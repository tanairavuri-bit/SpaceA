using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance {get;private set;}
    public PlayerHealth health; public AsteroidSpawner spawner;
    public int Score {get;private set;} public int Kills {get;private set;} public int Wave {get;private set;}=1;
    public float Survival {get;private set;} public bool Paused {get;private set;} public bool GameOver {get;private set;}
    float waveClock;
    void Awake(){Instance=this;}
    void Update()
    {
        if(GameOver)return;
        if(Input.GetKeyDown(KeyCode.Escape))Paused=!Paused;
        Time.timeScale=Paused?0:1;
        if(Paused)return;
        Survival+=Time.deltaTime;waveClock+=Time.deltaTime;
        int next=1+Mathf.FloorToInt(Survival/35f);
        if(next!=Wave){Wave=next;spawner.SetWave(Wave);}
    }
    public void SetPaused(bool value){if(!GameOver)Paused=value;}
    public void AsteroidKilled(int points){Score+=points;Kills++;}
    public void ReachedShip(Asteroid a){health.Damage(a.damage);Destroy(a.gameObject);if(health.Current<=0){GameOver=true;Time.timeScale=0;}}
    public void Restart(){Time.timeScale=1;SceneManager.LoadScene("GameScene");}
    public void MainMenu(){Time.timeScale=1;SceneManager.LoadScene("MainMenu");}
    void OnDestroy(){if(Instance==this)Instance=null;Time.timeScale=1;}
}
