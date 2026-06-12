using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.Pool;


public class CoinSpawner : MonoBehaviour
{
    [SerializeField] private List<Transform> _spawnPoints;
    [SerializeField] private Coin _prefab;

    [SerializeField] private float _spawnInterval;

    [SerializeField] private int _poolMaxSize;
    [SerializeField] private int _poolCapacity;

    private Dictionary<Transform, Coin> _activeCoins = new Dictionary<Transform, Coin>();
    private Dictionary<Transform, Coroutine> _spawnCoroutines = new Dictionary<Transform, Coroutine>();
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
            SpawnCoin(point);
    }

    private Coin Create()
    {
        return Instantiate(_prefab);
    }

    private void SpawnCoin(Transform point)
    {
        Coin coin = _pool.Get();
        coin.transform.position = point.position;

        _activeCoins[point] = coin;
    }

    private void Get(Coin coin)
    {
        coin.Initialize(coin.transform.position);
        coin.gameObject.SetActive(true);

        coin.Collected += ReturnToPool;
    }

    private void ReturnToPool(Coin coin)
    {
        if (coin.gameObject.activeSelf == false)
            return;

        coin.gameObject.SetActive(false);
        _activeCoins.Remove(coin.transform);

        InspectCoinCoroutines(coin.transform);

        coin.Collected -= ReturnToPool;

        coin.SetDefaultSettings();
        _pool.Release(coin);
    }

    private void InspectCoinCoroutines(Transform point)
    {
        if (_spawnCoroutines.TryGetValue(point, out Coroutine oldCoroutine))
        {
            StopCoroutine(oldCoroutine);
            _spawnCoroutines.Remove(point);
        }

        Coroutine coroutine = StartCoroutine(SpawnTimer(point));
        _spawnCoroutines[point] = coroutine;
    }

    private IEnumerator SpawnTimer(Transform point)
    {
        var wait = new WaitForSeconds(_spawnInterval);

        yield return wait;
        
        if (!_activeCoins.ContainsKey(point))
            SpawnCoin(point);

        _spawnCoroutines.Remove(point);
    }
}