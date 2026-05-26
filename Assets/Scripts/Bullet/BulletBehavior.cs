using UnityEngine;
using UnityEngine.SceneManagement;

public class BulletBehavior : MonoBehaviour
{
    private float _lifeTime = 5f;
    private float _speed = 5f;
    private Vector2 _spawnPoint;
    private float _timer = 0f;

    void Start()
    {
        _spawnPoint = new Vector2(transform.position.x, transform.position.y);
        Destroy(gameObject, _lifeTime);
    }

    private void Update()
    {
        if (_timer > _lifeTime)
        {
            Destroy(this.gameObject);
        }
        _timer += Time.deltaTime;
        transform.position = Movement(_timer);
    }

    private Vector2 Movement(float timer)
    {
        float x = timer * _speed * transform.right.x;
        float y = timer * _speed * transform.right.y;
        return new Vector2(x + _spawnPoint.x, y + _spawnPoint.y);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(SceneNames.Boss);
            Destroy(gameObject);
        }
    }
}
