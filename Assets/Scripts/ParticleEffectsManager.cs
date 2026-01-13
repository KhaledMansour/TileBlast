using System.Collections.Generic;
using UnityEngine;

public class ParticleEffectsManager : MonoBehaviour
{
	[System.Serializable]
	public class ParticleEffectPrefabs
	{
		public GameObject matchExplosion;
		public GameObject sparkles;
		public GameObject starBurst;
		public GameObject trailEffect;
		public GameObject comboEffect;
	}

	[SerializeField]
	private ParticleEffectPrefabs particlePrefabs;

	[SerializeField]
	private int poolSize = 20;

	[SerializeField]
	private Transform particleParent;

	private Dictionary<GameObject, Queue<ParticleSystem>> particlePools;
	private Dictionary<TileColor, Color> tileColorMap;

	public static ParticleEffectsManager Instance { get; private set; }

	void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
			InitializePools();
			InitializeColorMap();
		}
		else
		{
			Destroy(gameObject);
		}
	}

	private void InitializePools()
	{
		particlePools = new Dictionary<GameObject, Queue<ParticleSystem>>();

		if (particleParent == null)
		{
			GameObject parentObj = new GameObject("ParticlePool");
			parentObj.transform.SetParent(transform);
			particleParent = parentObj.transform;
		}

		// Initialize pools for each particle type
		if (particlePrefabs.matchExplosion != null)
			CreatePool(particlePrefabs.matchExplosion);
		if (particlePrefabs.sparkles != null)
			CreatePool(particlePrefabs.sparkles);
		if (particlePrefabs.starBurst != null)
			CreatePool(particlePrefabs.starBurst);
		if (particlePrefabs.trailEffect != null)
			CreatePool(particlePrefabs.trailEffect);
		if (particlePrefabs.comboEffect != null)
			CreatePool(particlePrefabs.comboEffect);
	}

	private void CreatePool(GameObject prefab)
	{
		Queue<ParticleSystem> pool = new Queue<ParticleSystem>();
		for (int i = 0; i < poolSize; i++)
		{
			GameObject particleObj = Instantiate(prefab, particleParent);
			ParticleSystem ps = particleObj.GetComponent<ParticleSystem>();
			if (ps == null)
			{
				ps = particleObj.AddComponent<ParticleSystem>();
			}
			particleObj.SetActive(false);
			pool.Enqueue(ps);
		}
		particlePools[prefab] = pool;
	}

	private void InitializeColorMap()
	{
		tileColorMap = new Dictionary<TileColor, Color>
		{
			{ TileColor.Blue, new Color(0.2f, 0.6f, 1f, 1f) },
			{ TileColor.Green, new Color(0.2f, 0.9f, 0.3f, 1f) },
			{ TileColor.Pink, new Color(1f, 0.4f, 0.8f, 1f) },
			{ TileColor.Purple, new Color(0.7f, 0.3f, 1f, 1f) },
			{ TileColor.Red, new Color(1f, 0.3f, 0.3f, 1f) },
			{ TileColor.Yellow, new Color(1f, 0.9f, 0.2f, 1f) }
		};
	}

	private ParticleSystem GetParticleFromPool(GameObject prefab)
	{
		if (prefab == null || !particlePools.ContainsKey(prefab))
			return null;

		Queue<ParticleSystem> pool = particlePools[prefab];
		ParticleSystem ps;

		if (pool.Count > 0)
		{
			ps = pool.Dequeue();
		}
		else
		{
			GameObject particleObj = Instantiate(prefab, particleParent);
			ps = particleObj.GetComponent<ParticleSystem>();
			if (ps == null)
			{
				ps = particleObj.AddComponent<ParticleSystem>();
			}
		}

		return ps;
	}

	private void ReturnParticleToPool(GameObject prefab, ParticleSystem ps)
	{
		if (prefab == null || ps == null || !particlePools.ContainsKey(prefab))
			return;

		ps.Stop();
		ps.gameObject.SetActive(false);
		particlePools[prefab].Enqueue(ps);
	}

	public void PlayMatchExplosion(Vector3 position, TileColor tileColor, TileCategory tileCategory)
	{
		if (particlePrefabs.matchExplosion == null)
			return;

		ParticleSystem ps = GetParticleFromPool(particlePrefabs.matchExplosion);
		if (ps == null)
			return;

		ps.transform.position = position;
		ps.gameObject.SetActive(true);

		// Set particle color based on tile color
		SetParticleColor(ps, tileColor);

		// Adjust intensity based on match category
		AdjustParticleIntensity(ps, tileCategory);

		ps.Play();

		// Return to pool after duration
		StartCoroutine(ReturnToPoolAfterDuration(particlePrefabs.matchExplosion, ps, ps.main.duration + ps.main.startLifetime.constantMax));
	}

	public void PlaySparkles(Vector3 position, TileColor tileColor)
	{
		if (particlePrefabs.sparkles == null)
			return;

		ParticleSystem ps = GetParticleFromPool(particlePrefabs.sparkles);
		if (ps == null)
			return;

		ps.transform.position = position;
		ps.gameObject.SetActive(true);
		SetParticleColor(ps, tileColor);
		ps.Play();

		StartCoroutine(ReturnToPoolAfterDuration(particlePrefabs.sparkles, ps, ps.main.duration + ps.main.startLifetime.constantMax));
	}

	public void PlayStarBurst(Vector3 position, TileColor tileColor)
	{
		if (particlePrefabs.starBurst == null)
			return;

		ParticleSystem ps = GetParticleFromPool(particlePrefabs.starBurst);
		if (ps == null)
			return;

		ps.transform.position = position;
		ps.gameObject.SetActive(true);
		SetParticleColor(ps, tileColor);
		ps.Play();

		StartCoroutine(ReturnToPoolAfterDuration(particlePrefabs.starBurst, ps, ps.main.duration + ps.main.startLifetime.constantMax));
	}

	public ParticleSystem PlayTrailEffect(Transform targetTransform, TileColor tileColor)
	{
		if (particlePrefabs.trailEffect == null)
			return null;

		ParticleSystem ps = GetParticleFromPool(particlePrefabs.trailEffect);
		if (ps == null)
			return null;

		ps.transform.SetParent(targetTransform);
		ps.transform.localPosition = Vector3.zero;
		ps.gameObject.SetActive(true);
		SetParticleColor(ps, tileColor);
		ps.Play();

		return ps;
	}

	public void StopTrailEffect(ParticleSystem ps)
	{
		if (ps == null)
			return;

		ps.Stop();
		ps.transform.SetParent(particleParent);
		StartCoroutine(ReturnToPoolAfterDuration(particlePrefabs.trailEffect, ps, ps.main.startLifetime.constantMax));
	}

	public void PlayComboEffect(Vector3 position, TileCategory tileCategory)
	{
		if (particlePrefabs.comboEffect == null)
			return;

		ParticleSystem ps = GetParticleFromPool(particlePrefabs.comboEffect);
		if (ps == null)
			return;

		ps.transform.position = position;
		ps.gameObject.SetActive(true);

		// Use rainbow colors for combo effects
		var main = ps.main;
		var colorOverLifetime = ps.colorOverLifetime;
		colorOverLifetime.enabled = true;
		Gradient gradient = new Gradient();
		gradient.SetKeys(
			new GradientColorKey[] {
				new GradientColorKey(Color.red, 0.0f),
				new GradientColorKey(Color.yellow, 0.33f),
				new GradientColorKey(Color.green, 0.66f),
				new GradientColorKey(Color.blue, 1.0f)
			},
			new GradientAlphaKey[] {
				new GradientAlphaKey(1.0f, 0.0f),
				new GradientAlphaKey(1.0f, 1.0f)
			}
		);
		var colorModule = colorOverLifetime;
		colorModule.color = new ParticleSystem.MinMaxGradient(gradient);

		AdjustParticleIntensity(ps, tileCategory);
		ps.Play();

		StartCoroutine(ReturnToPoolAfterDuration(particlePrefabs.comboEffect, ps, ps.main.duration + ps.main.startLifetime.constantMax));
	}

	private void SetParticleColor(ParticleSystem ps, TileColor tileColor)
	{
		if (!tileColorMap.ContainsKey(tileColor))
			return;

		Color particleColor = tileColorMap[tileColor];
		var main = ps.main;
		main.startColor = particleColor;

		// Also set color over lifetime for gradient effect
		var colorOverLifetime = ps.colorOverLifetime;
		colorOverLifetime.enabled = true;
		Gradient gradient = new Gradient();
		Color lighterColor = new Color(
			Mathf.Min(1f, particleColor.r + 0.3f),
			Mathf.Min(1f, particleColor.g + 0.3f),
			Mathf.Min(1f, particleColor.b + 0.3f),
			1f
		);
		gradient.SetKeys(
			new GradientColorKey[] {
				new GradientColorKey(particleColor, 0.0f),
				new GradientColorKey(lighterColor, 0.5f),
				new GradientColorKey(particleColor, 1.0f)
			},
			new GradientAlphaKey[] {
				new GradientAlphaKey(1.0f, 0.0f),
				new GradientAlphaKey(1.0f, 0.5f),
				new GradientAlphaKey(0.0f, 1.0f)
			}
		);
		var colorModule = colorOverLifetime;
		colorModule.color = new ParticleSystem.MinMaxGradient(gradient);
	}

	private void AdjustParticleIntensity(ParticleSystem ps, TileCategory tileCategory)
	{
		var emission = ps.emission;
		var main = ps.main;
		float intensityMultiplier = 1f;

		switch (tileCategory)
		{
			case TileCategory.Default:
				// Standard intensity
				intensityMultiplier = 1f;
				break;
			case TileCategory.GroupA:
				// Medium intensity - increase particle count
				intensityMultiplier = 1.5f;
				break;
			case TileCategory.GroupB:
				// High intensity
				intensityMultiplier = 2f;
				break;
			case TileCategory.GroupC:
				// Very high intensity
				intensityMultiplier = 3f;
				break;
		}

		// Adjust rate over time if enabled
		if (emission.rateOverTime.mode == ParticleSystemCurveMode.Constant)
		{
			var rateOverTime = emission.rateOverTime;
			rateOverTime.constant = rateOverTime.constant * intensityMultiplier;
			emission.rateOverTime = rateOverTime;
		}

		// Adjust burst count if bursts exist
		if (emission.burstCount > 0)
		{
			for (int i = 0; i < emission.burstCount; i++)
			{
				var burst = emission.GetBurst(i);
				var minCount = burst.count.constantMin * intensityMultiplier;
				var maxCount = burst.count.constantMax * intensityMultiplier;
				emission.SetBurst(i, new ParticleSystem.Burst(burst.time, minCount, maxCount));
			}
		}
	}

	private System.Collections.IEnumerator ReturnToPoolAfterDuration(GameObject prefab, ParticleSystem ps, float duration)
	{
		yield return new WaitForSeconds(duration);
		ReturnParticleToPool(prefab, ps);
	}
}
