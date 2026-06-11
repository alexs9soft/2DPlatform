using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;


public class CoinSpawner : MonoBehaviour
{
    [SerializeField] private List<Transform> _spawnPoints;
    [SerializeField] private Coin _prefab;

    [SerializeField] private float _spawnInterval;

    [SerializeField] private int _poolMaxSize;
    [SerializeField] private int _poolCapacity;

    [SerializeField] private PlayerCollision _collision;

    private Dictionary<Transform, Coin> _activeCoins = new Dictionary<Transform, Coin>();
    private ObjectPool<Coin> _pool;

    private void Awake()
    {
        _pool = new ObjectPool<Coin>(
            createFunc: Create,
            actionOnGet: (obj) => Get(obj),
            actionOnRelease: (obj) => obj.gameObject.SetActive(false),
            actionOnDestroy: (obj) => Destroy(obj.gameObject),
            collectionCheck: true,
            defaultCapacity: _poolCapacity,
            maxSize: _poolMaxSize
        );
    }

    private void Start()
    {
        foreach (Transform point in _spawnPoints)
            SpawnCoin(point.position);
    }

    private void OnEnable()
    {
        _collision.CollisionCoin += ReturnToPool;
    }

    private void OnDisable()
    {
        _collision.CollisionCoin -= ReturnToPool;
    }

    private Coin Create()
    {
        return Instantiate(_prefab);
    }

    private void SpawnCoin(Vector2 position)
    {
        Coin coin = _pool.Get();
        coin.transform.position = position;

        _activeCoins[coin.transform] = coin;
    }

    private void Get(Coin coin)
    {
        coin.Initialize(coin.transform.position);
        coin.gameObject.SetActive(true);
    }

    private void ReturnToPool(GameObject coinObject)
    {
        if (coinObject.TryGetComponent<Coin>(out var coin))
        {
            if (coin.gameObject.activeSelf == false) 
                return;

            coin.gameObject.SetActive(false);
            coin.SetDefaultSettings();

            _activeCoins.Remove(coin.transform);
            StartCoroutine(SpawnTimer(coin.transform));

            _pool.Release(coin);
        }
    }

    private IEnumerator SpawnTimer(Transform point)
    {
        var wait = new WaitForSeconds(_spawnInterval);

        while (enabled)
        {
            yield return wait;

            if (!_activeCoins.ContainsKey(point))
                SpawnCoin(point.position);
        }
    }
}