using UnityEngine;
using UnityEngine.Pool;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Transform _spawnPoints;
    [SerializeField] private Enemy _prefab;
    [SerializeField] private Transform _targetPositon;

    [SerializeField] private float _spawnInterval;

    [SerializeField] private int _poolMaxSize;
    [SerializeField] private int _poolCapacity;

    [SerializeField] private PlayerCollision _collision;

    private ObjectPool<Enemy> _pool;

    private void Awake()
    {
        _pool = new ObjectPool<Enemy>(
            createFunc: Create,
            actionOnGet: (obj) => OnGet(obj),
            actionOnRelease: (obj) => obj.gameObject.SetActive(false),
            actionOnDestroy: (obj) => Destroy(obj.gameObject),
            collectionCheck: true,
            defaultCapacity: _poolCapacity,
            maxSize: _poolMaxSize
        );
    }

    private void Start()
    {
        SpawnEnemy(_spawnPoints.position);
    }

    private void OnEnable()
    {
        _collision.CollisionEnemy += ReturnToPool;
    }

    private void OnDisable()
    {
        _collision.CollisionEnemy -= ReturnToPool;
    }

    private Enemy Create()
    {
        return Instantiate(_prefab);
    }

    private void ReturnToPool(GameObject coinObject)
    {
        if (coinObject.TryGetComponent<Enemy>(out var enemy))
        {
            enemy.gameObject.SetActive(false);
            enemy.SetDefaultSettings();

            _pool.Release(enemy);
        }
    }

    private void SpawnEnemy(Vector2 position)
    {
        Enemy enemy = _pool.Get();

        enemy.transform.position = position;
    }

    private void OnGet(Enemy enemy)
    {
        enemy.Initialize(transform.position, _targetPositon.position);
        enemy.gameObject.SetActive(true);
    }
}
