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

    private Dictionary<Transform, Coin> _activeCoins = new Dictionary<Transform, Coin>();

    private ObjectPool<Coin> _pool;

    private void Awake()
    {
        _pool = new ObjectPool<Coin>(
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
        for (int i = 0; i < _spawnPoints.Count; i++)
        {
            SpawnCoin(_spawnPoints[i].position);
        }
    }

    private Coin Create()
    {
        Coin coin = Instantiate(_prefab);
        return coin;
    }

    private void SpawnCoin(Vector2 position)
    {
        Coin coin = _pool.Get();
        coin.transform.position = position;

        Transform point = _spawnPoints.Find(p => (Vector2)p.position == position);

        if (point != null)
            _activeCoins[point] = coin;
    }

    private void OnGet(Coin coin)
    {
        coin.Initialize(transform.position);
        coin.gameObject.SetActive(true);

        coin.DestroyCoin += OnRelease;
    }

    private void OnRelease(Coin coin)
    {
        coin.gameObject.SetActive(false);
        coin.SetDefaultSettings();

        Transform point = null;

        foreach (var active in _activeCoins)
        {
            if (active.Value == coin)
            {
                point = active.Key;
                break;
            }
        }

        if (point != null)
        {
            _activeCoins.Remove(point);
            StartCoroutine(SpawnTimer(point));
        }

        ReturnToPool(coin);
    }

    private void ReturnToPool(Coin coin)
    {
        _pool.Release(coin);

        coin.DestroyCoin -= OnRelease;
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