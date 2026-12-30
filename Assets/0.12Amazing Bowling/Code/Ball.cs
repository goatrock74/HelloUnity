using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class Ball : MonoBehaviour
{
    public LayerMask whatIsprop;

    public ParticleSystem explosionParticle;

    public AudioSource explosionAudio;

    public float maxDamage = 100f;
    //최대 데미지

    public float explosionForce = 1000f;
    //주변에 게임 오브젝트에 주는 힘

    public float lifeTime = 10f;
    //공의 생명주기

    public float explosionRadius = 20f;
    //공의 폭발 반경

    private void Start()
    {
        Destroy(gameObject, lifeTime);
        //10초의 공의 생명주기
    }

    private void OnTriggerEnter(Collider other) 
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius, whatIsprop);
        //현제 게임오브젝트로부터 explosionRadius반지름만큼의 떨어진 모든 layer가 prop인
        //collider들을 가져오겠다.

        for(int i = 0; i < colliders.Length; i++)
        {
            Rigidbody targetRigbody = colliders[i].GetComponent<Rigidbody>();

            targetRigbody.AddExplosionForce(explosionForce, transform.position, explosionRadius);

            Prop targetProp = colliders[i].GetComponent<Prop>();

            float damage = CalculateDamage(colliders[i].transform.position);

            targetProp.Takedamage(damage);
        }

        explosionParticle.transform.parent = null;
        //부모에서 벗어나기

        explosionParticle.Play();
        explosionAudio.Play();

        Destroy(explosionParticle.gameObject, explosionParticle.main.duration);
        Destroy(gameObject);
        
    }


    private float CalculateDamage(Vector3 targetPosition)
    {
        Vector3 explosionToTarget = targetPosition - transform.position;
        
        float distance = explosionToTarget.magnitude;

        float edgeToCenterDistance = explosionRadius - distance;

        float percentage = edgeToCenterDistance / explosionRadius;

        float damage = maxDamage * percentage;

        damage = Mathf.Max(0, damage);

        return damage;
    }
}
