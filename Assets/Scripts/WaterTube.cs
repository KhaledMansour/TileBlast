using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WaterTube : MonoBehaviour
{
	[System.Serializable]
	public class WaterSlot
	{
		public WaterColor color;
		public float fillAmount; // 0 to 1

		public WaterSlot(WaterColor color, float fillAmount)
		{
			this.color = color;
			this.fillAmount = fillAmount;
		}
	}

	[Header("Tube Settings")]
	[SerializeField]
	private int maxWaterSlots = 4;

	[SerializeField]
	private float slotHeight = 0.25f;

	[SerializeField]
	private bool isSelectable = true;

	[Header("Visual Components")]
	[SerializeField]
	private Transform waterMaskContainer;

	[SerializeField]
	private GameObject waterMaskPrefab;

	[SerializeField]
	private MeshRenderer tubeRenderer;

	[Header("Animation Settings")]
	[SerializeField]
	private float pourAnimationDuration = 0.5f;

	[SerializeField]
	private AnimationCurve pourCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

	private List<WaterSlot> waterSlots;
	private List<WaterMask> waterMasks;
	private bool isSelected = false;
	private bool isPouring = false;
	private Vector3 originalScale;

	public int MaxWaterSlots => maxWaterSlots;
	public int CurrentWaterCount => waterSlots.Count;
	public bool IsFull => waterSlots.Count >= maxWaterSlots;
	public bool IsEmpty => waterSlots.Count == 0;
	public bool IsSelectable => isSelectable;
	public bool IsSelected => isSelected;
	public bool IsPouring => isPouring;

	void Awake()
	{
		waterSlots = new List<WaterSlot>();
		waterMasks = new List<WaterMask>();
		originalScale = transform.localScale;

		if (waterMaskContainer == null)
		{
			GameObject container = new GameObject("WaterMaskContainer");
			container.transform.SetParent(transform);
			container.transform.localPosition = Vector3.zero;
			container.transform.localRotation = Quaternion.identity;
			waterMaskContainer = container.transform;
		}
	}

	public void Initialize(int slots, List<WaterColor> initialColors = null)
	{
		maxWaterSlots = slots;
		waterSlots.Clear();
		ClearWaterMasks();

		if (initialColors != null && initialColors.Count > 0)
		{
			foreach (var color in initialColors)
			{
				if (color != WaterColor.Clear)
				{
					AddWaterSlot(color, 1f);
				}
			}
		}

		UpdateVisuals();
	}

	public bool CanPourInto(WaterTube targetTube)
	{
		if (targetTube == null || targetTube == this)
			return false;

		if (IsEmpty)
			return false;

		if (targetTube.IsFull)
			return false;

		WaterColor topColor = GetTopColor();
		if (topColor == WaterColor.Clear)
			return false;

		// Can pour if target is empty or has same color on top
		if (targetTube.IsEmpty)
			return true;

		WaterColor targetTopColor = targetTube.GetTopColor();
		return targetTopColor == topColor;
	}

	public bool PourInto(WaterTube targetTube, System.Action onComplete = null)
	{
		if (!CanPourInto(targetTube))
			return false;

		isPouring = true;
		WaterColor pourColor = GetTopColor();
		float pourAmount = GetTopSlotFillAmount();

		StartCoroutine(PourAnimation(targetTube, pourColor, pourAmount, onComplete));
		return true;
	}

	private System.Collections.IEnumerator PourAnimation(WaterTube target, WaterColor color, float amount, System.Action onComplete)
	{
		// Remove from source
		RemoveTopSlot();
		UpdateVisuals();

		// Add to target
		target.AddWaterSlot(color, amount);
		target.UpdateVisuals();

		// Animate pour
		float elapsed = 0f;
		while (elapsed < pourAnimationDuration)
		{
			elapsed += Time.deltaTime;
			float t = pourCurve.Evaluate(elapsed / pourAnimationDuration);
			// Could add visual effects here (particle trail, etc.)
			yield return null;
		}

		isPouring = false;
		onComplete?.Invoke();
	}

	public WaterColor GetTopColor()
	{
		if (waterSlots.Count == 0)
			return WaterColor.Clear;

		return waterSlots[waterSlots.Count - 1].color;
	}

	public float GetTopSlotFillAmount()
	{
		if (waterSlots.Count == 0)
			return 0f;

		return waterSlots[waterSlots.Count - 1].fillAmount;
	}

	public void AddWaterSlot(WaterColor color, float fillAmount = 1f)
	{
		if (IsFull)
			return;

		// Merge with existing slot if same color
		if (waterSlots.Count > 0 && waterSlots[waterSlots.Count - 1].color == color)
		{
			waterSlots[waterSlots.Count - 1].fillAmount = Mathf.Clamp01(waterSlots[waterSlots.Count - 1].fillAmount + fillAmount);
		}
		else
		{
			waterSlots.Add(new WaterSlot(color, Mathf.Clamp01(fillAmount)));
		}

		UpdateVisuals();
	}

	public void RemoveTopSlot()
	{
		if (waterSlots.Count > 0)
		{
			waterSlots.RemoveAt(waterSlots.Count - 1);
		}
	}

	public void ClearWater()
	{
		waterSlots.Clear();
		ClearWaterMasks();
		UpdateVisuals();
	}

	private void ClearWaterMasks()
	{
		foreach (var mask in waterMasks)
		{
			if (mask != null)
				Destroy(mask.gameObject);
		}
		waterMasks.Clear();
	}

	private void UpdateVisuals()
	{
		ClearWaterMasks();

		if (waterSlots.Count == 0)
			return;

		float currentY = 0f;
		float slotHeightNormalized = 1f / maxWaterSlots;
		float tubeHeight = 1f; // Actual tube height in world units

		for (int i = 0; i < waterSlots.Count; i++)
		{
			WaterSlot slot = waterSlots[i];
			
			GameObject maskObj;
			if (waterMaskPrefab != null)
			{
				maskObj = Instantiate(waterMaskPrefab, waterMaskContainer);
			}
			else
			{
				// Create default 3D water mask
				maskObj = new GameObject($"WaterMask_{i}");
				maskObj.transform.SetParent(waterMaskContainer);
				
				// Add cylinder mesh for 3D effect
				MeshFilter meshFilter = maskObj.AddComponent<MeshFilter>();
				MeshRenderer meshRenderer = maskObj.AddComponent<MeshRenderer>();
				
				// Create cylinder mesh
				meshFilter.mesh = CreateWaterCylinderMesh(0.45f, slotHeightNormalized, 32);
				
				// Setup material
				Material waterMat = new Material(Shader.Find("Standard"));
				SetupWaterMaterial(waterMat);
				meshRenderer.material = waterMat;
			}

			WaterMask waterMask = maskObj.GetComponent<WaterMask>();
			if (waterMask == null)
			{
				waterMask = maskObj.AddComponent<WaterMask>();
			}

			// Position for 3D stacking - each mask sits on top of previous
			float maskHeight = slotHeightNormalized * slot.fillAmount * tubeHeight;
			maskObj.transform.localPosition = new Vector3(0, currentY + maskHeight * 0.5f, 0);
			maskObj.transform.localScale = new Vector3(0.9f, 1f, 0.9f); // Width/depth scale, height handled by fill
			maskObj.transform.localRotation = Quaternion.identity;

			// Set color and fill amount
			waterMask.SetWaterColor(slot.color);
			waterMask.SetFillAmount(slot.fillAmount, false);

			waterMasks.Add(waterMask);
			currentY += maskHeight; // Stack next mask on top
		}
	}
	
	private Mesh CreateWaterCylinderMesh(float radius, float height, int segments)
	{
		Mesh mesh = new Mesh();
		mesh.name = "WaterCylinder";
		
		int vertexCount = (segments + 1) * 2; // Top and bottom circles
		Vector3[] vertices = new Vector3[vertexCount];
		Vector2[] uv = new Vector2[vertexCount];
		int[] triangles = new int[segments * 6];
		
		// Create vertices for top and bottom circles
		for (int i = 0; i <= segments; i++)
		{
			float angle = 2 * Mathf.PI * i / segments;
			float x = Mathf.Cos(angle) * radius;
			float z = Mathf.Sin(angle) * radius;
			
			// Bottom circle
			vertices[i] = new Vector3(x, 0, z);
			uv[i] = new Vector2((float)i / segments, 0);
			
			// Top circle
			vertices[i + segments + 1] = new Vector3(x, height, z);
			uv[i + segments + 1] = new Vector2((float)i / segments, 1);
		}
		
		// Create triangles for sides
		int triIndex = 0;
		for (int i = 0; i < segments; i++)
		{
			int bottom1 = i;
			int bottom2 = i + 1;
			int top1 = i + segments + 1;
			int top2 = i + segments + 2;
			
			// First triangle
			triangles[triIndex++] = bottom1;
			triangles[triIndex++] = top1;
			triangles[triIndex++] = bottom2;
			
			// Second triangle
			triangles[triIndex++] = bottom2;
			triangles[triIndex++] = top1;
			triangles[triIndex++] = top2;
		}
		
		mesh.vertices = vertices;
		mesh.uv = uv;
		mesh.triangles = triangles;
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		
		return mesh;
	}
	
	private void SetupWaterMaterial(Material mat)
	{
		mat.SetFloat("_Mode", 3); // Transparent
		mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
		mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
		mat.SetInt("_ZWrite", 0);
		mat.DisableKeyword("_ALPHATEST_ON");
		mat.EnableKeyword("_ALPHABLEND_ON");
		mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
		mat.renderQueue = 3000;
	}

	public void SetSelected(bool selected)
	{
		isSelected = selected;
		
		// Visual feedback
		if (selected)
		{
			transform.localScale = originalScale * 1.1f;
		}
		else
		{
			transform.localScale = originalScale;
		}
	}

	public bool IsComplete()
	{
		if (IsEmpty)
			return false;

		// Check if all slots are same color and tube is full
		if (waterSlots.Count != maxWaterSlots)
			return false;

		WaterColor firstColor = waterSlots[0].color;
		return waterSlots.All(slot => slot.color == firstColor && slot.fillAmount >= 1f);
	}

	private void OnMouseDown()
	{
		if (isSelectable && !isPouring)
		{
			WaterSortGameManager.Instance?.OnTubeClicked(this);
		}
	}

	public List<WaterColor> GetWaterColors()
	{
		return waterSlots.Select(slot => slot.color).ToList();
	}
}
