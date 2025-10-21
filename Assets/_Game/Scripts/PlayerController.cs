using UnityEngine;
using UnityEngine.Events;

public class PlayerController : MonoBehaviour
{

    public int hp = 10;
    public UnityEvent OnDeath;

    void Start()
    {
        
    }

    void Update()
    {
        
    }
    
    public void Damage(int damage)
    {
        this.hp -= damage;
        if(this.hp <= 0)
        {
            Dead();
        }    

    }

    public void Dead()
    {
        this.hp = 0;
        OnDeath?.Invoke();
    }
}
