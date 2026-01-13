using System.Collections.Generic;
using UnityEngine;

public class WaterSortGameManager : MonoBehaviour
{
	public static WaterSortGameManager Instance { get; private set; }

	[Header("Tube Settings")]
	[SerializeField]
	private GameObject waterTubePrefab;

	[SerializeField]
	private int tubesPerRow = 6;

	[SerializeField]
	private float tubeSpacing = 1.5f;

	[SerializeField]
	private int waterSlotsPerTube = 4;

	[Header("Level Settings")]
	[SerializeField]
	private List<LevelConfiguration> levelConfigurations;

	private List<WaterTube> tubes;
	private WaterTube selectedTube;
	private bool isProcessing = false;

	void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
		else
		{
			Destroy(gameObject);
		}

		tubes = new List<WaterTube>();
	}

	void Start()
	{
		InitializeLevel(0); // Initialize first level
	}

	public void InitializeLevel(int levelIndex)
	{
		ClearTubes();

		if (levelConfigurations == null || levelIndex >= levelConfigurations.Count)
		{
			CreateDefaultLevel();
			return;
		}

		LevelConfiguration config = levelConfigurations[levelIndex];
		CreateLevelFromConfiguration(config);
	}

	private void CreateDefaultLevel()
	{
		// Create a simple default level with 6 tubes, 4 slots each
		CreateTubes(6, 4, GetDefaultWaterSetup());
	}

	private void CreateLevelFromConfiguration(LevelConfiguration config)
	{
		CreateTubes(config.tubeCount, config.slotsPerTube, config.initialWaterSetup);
	}

	private void CreateTubes(int tubeCount, int slotsPerTube, List<List<WaterColor>> waterSetup)
	{
		waterSlotsPerTube = slotsPerTube;
		int rows = Mathf.CeilToInt((float)tubeCount / tubesPerRow);
		float startX = -(tubesPerRow - 1) * tubeSpacing * 0.5f;
		float startY = (rows - 1) * tubeSpacing * 0.5f;

		for (int i = 0; i < tubeCount; i++)
		{
			int row = i / tubesPerRow;
			int col = i % tubesPerRow;
			Vector3 position = new Vector3(startX + col * tubeSpacing, startY - row * tubeSpacing, 0);

			GameObject tubeObj;
			if (waterTubePrefab != null)
			{
				tubeObj = Instantiate(waterTubePrefab, transform);
			}
			else
			{
				tubeObj = new GameObject($"WaterTube_{i}");
				tubeObj.transform.SetParent(transform);
				tubeObj.AddComponent<WaterTube>();
			}

			tubeObj.transform.position = position;

			WaterTube tube = tubeObj.GetComponent<WaterTube>();
			if (tube == null)
			{
				tube = tubeObj.AddComponent<WaterTube>();
			}

			// Initialize tube with water setup
			List<WaterColor> colors = i < waterSetup.Count ? waterSetup[i] : new List<WaterColor>();
			tube.Initialize(slotsPerTube, colors);

			tubes.Add(tube);
		}
	}

	private List<List<WaterColor>> GetDefaultWaterSetup()
	{
		// Default: 4 tubes with mixed colors, 2 empty tubes
		return new List<List<WaterColor>>
		{
			new List<WaterColor> { WaterColor.Red, WaterColor.Blue, WaterColor.Green, WaterColor.Yellow },
			new List<WaterColor> { WaterColor.Red, WaterColor.Blue, WaterColor.Green, WaterColor.Yellow },
			new List<WaterColor> { WaterColor.Purple, WaterColor.Pink, WaterColor.Orange, WaterColor.Brown },
			new List<WaterColor> { WaterColor.Purple, WaterColor.Pink, WaterColor.Orange, WaterColor.Brown },
			new List<WaterColor>(), // Empty
			new List<WaterColor>()  // Empty
		};
	}

	public void OnTubeClicked(WaterTube tube)
	{
		if (isProcessing || tube == null)
			return;

		if (selectedTube == null)
		{
			// Select tube
			if (!tube.IsEmpty)
			{
				selectedTube = tube;
				tube.SetSelected(true);
			}
		}
		else
		{
			// Try to pour
			if (selectedTube == tube)
			{
				// Deselect
				selectedTube.SetSelected(false);
				selectedTube = null;
			}
			else
			{
				// Attempt pour
				isProcessing = true;
				selectedTube.PourInto(tube, OnPourComplete);
			}
		}
	}

	private void OnPourComplete()
	{
		isProcessing = false;
		
		if (selectedTube != null)
		{
			selectedTube.SetSelected(false);
			selectedTube = null;
		}

		CheckWinCondition();
	}

	private void CheckWinCondition()
	{
		bool allComplete = true;
		foreach (var tube in tubes)
		{
			if (!tube.IsEmpty && !tube.IsComplete())
			{
				allComplete = false;
				break;
			}
		}

		if (allComplete)
		{
			OnLevelComplete();
		}
	}

	private void OnLevelComplete()
	{
		Debug.Log("Level Complete!");
		// Add level complete logic here (UI, next level, etc.)
	}

	private void ClearTubes()
	{
		foreach (var tube in tubes)
		{
			if (tube != null)
				Destroy(tube.gameObject);
		}
		tubes.Clear();
		selectedTube = null;
	}

	[System.Serializable]
	public class LevelConfiguration
	{
		public string levelName;
		public int tubeCount;
		public int slotsPerTube;
		public List<List<WaterColor>> initialWaterSetup;
	}
}
