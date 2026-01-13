using System.Collections;
using UnityEngine;

public class WaterMask : MonoBehaviour
{
	[SerializeField]
	private MeshRenderer waterMeshRenderer;
	
	[SerializeField]
	private MeshRenderer topSurfaceRenderer; // Top surface for liquid
	
	[SerializeField]
	private Material waterMaterial;
	
	[SerializeField]
	private Material topSurfaceMaterial; // Material for top surface
	
	[SerializeField]
	private float fillSpeed = 2f;
	
	[SerializeField]
	private float pourSpeed = 3f;
	
	[SerializeField]
	private AnimationCurve fillCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
	
	[Header("3D Water Settings")]
	[SerializeField]
	private bool useCylinderMesh = true; // Use cylinder instead of cube
	
	[SerializeField]
	private float waterRadius = 0.45f; // Radius of water in tube
	
	private Material instanceMaterial;
	private Material topSurfaceInstanceMaterial;
	private GameObject topSurfaceObject;
	private float currentFillAmount = 0f;
	private float targetFillAmount = 0f;
	private Coroutine fillCoroutine;
	private WaterColor currentWaterColor = WaterColor.Clear;
	private float tubeHeight = 1f; // Height of the tube

	void Awake()
	{
		// Get or create water mesh renderer
		if (waterMeshRenderer == null)
		{
			waterMeshRenderer = GetComponent<MeshRenderer>();
		}
		
		// Create 3D cylinder mesh if using cylinder
		if (useCylinderMesh && GetComponent<MeshFilter>() != null)
		{
			MeshFilter meshFilter = GetComponent<MeshFilter>();
			if (meshFilter.sharedMesh == null || meshFilter.sharedMesh.name == "Cube" || meshFilter.sharedMesh.name.Contains("Cube"))
			{
				// Replace cube with cylinder
				meshFilter.mesh = CreateCylinderMesh(waterRadius, tubeHeight, 32);
			}
		}
		
		// Setup materials
		if (waterMeshRenderer != null && waterMaterial != null)
		{
			instanceMaterial = new Material(waterMaterial);
			waterMeshRenderer.material = instanceMaterial;
		}
		else if (waterMeshRenderer != null)
		{
			// Create default transparent material if none assigned
			instanceMaterial = new Material(Shader.Find("Standard"));
			SetupTransparentMaterial(instanceMaterial);
			waterMeshRenderer.material = instanceMaterial;
		}
		
		// Create top surface for 3D liquid effect
		CreateTopSurface();
	}
	
	private Mesh CreateCylinderMesh(float radius, float height, int segments)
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
	
	private void SetupTransparentMaterial(Material mat)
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
	
	private void CreateTopSurface()
	{
		if (topSurfaceObject != null)
			Destroy(topSurfaceObject);
		
		// Create top surface plane
		topSurfaceObject = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
		topSurfaceObject.name = "WaterTopSurface";
		topSurfaceObject.transform.SetParent(transform);
		topSurfaceObject.transform.localRotation = Quaternion.identity;
		topSurfaceObject.transform.localScale = new Vector3(waterRadius * 2, 0.01f, waterRadius * 2);
		
		// Remove collider
		Destroy(topSurfaceObject.GetComponent<Collider>());
		
		// Get renderer
		topSurfaceRenderer = topSurfaceObject.GetComponent<MeshRenderer>();
		
		// Setup material
		if (topSurfaceMaterial != null)
		{
			topSurfaceInstanceMaterial = new Material(topSurfaceMaterial);
			topSurfaceRenderer.material = topSurfaceInstanceMaterial;
		}
		else if (waterMaterial != null)
		{
			// Use water material if no top surface material specified
			topSurfaceInstanceMaterial = new Material(waterMaterial);
			topSurfaceRenderer.material = topSurfaceInstanceMaterial;
		}
		else
		{
			// Create default material
			topSurfaceInstanceMaterial = new Material(Shader.Find("Standard"));
			SetupTransparentMaterial(topSurfaceInstanceMaterial);
			topSurfaceRenderer.material = topSurfaceInstanceMaterial;
		}
		
		// Make top surface slightly brighter for liquid effect
		if (topSurfaceInstanceMaterial != null)
		{
			Color topColor = topSurfaceInstanceMaterial.color;
			topColor.r = Mathf.Min(1f, topColor.r * 1.2f);
			topColor.g = Mathf.Min(1f, topColor.g * 1.2f);
			topColor.b = Mathf.Min(1f, topColor.b * 1.2f);
			topSurfaceInstanceMaterial.color = topColor;
		}
	}

	public void SetWaterColor(WaterColor color)
	{
		currentWaterColor = color;
		Color unityColor = WaterColorHelper.GetUnityColor(color);
		
		if (instanceMaterial != null)
		{
			// Add transparency for water effect
			if (color != WaterColor.Clear)
			{
				unityColor.a = 0.85f;
			}
			instanceMaterial.SetColor("_Color", unityColor);
			instanceMaterial.SetColor("_BaseColor", unityColor); // For URP
		}
		
		// Update top surface color
		if (topSurfaceInstanceMaterial != null)
		{
			Color topColor = unityColor;
			topColor.r = Mathf.Min(1f, topColor.r * 1.2f);
			topColor.g = Mathf.Min(1f, topColor.g * 1.2f);
			topColor.b = Mathf.Min(1f, topColor.b * 1.2f);
			if (color != WaterColor.Clear)
			{
				topColor.a = 0.9f;
			}
			topSurfaceInstanceMaterial.SetColor("_Color", topColor);
			topSurfaceInstanceMaterial.SetColor("_BaseColor", topColor);
		}
	}

	public void SetFillAmount(float amount, bool animate = true)
	{
		targetFillAmount = Mathf.Clamp01(amount);
		
		if (animate && fillCoroutine != null)
		{
			StopCoroutine(fillCoroutine);
		}

		if (animate)
		{
			fillCoroutine = StartCoroutine(AnimateFillAmount(targetFillAmount));
		}
		else
		{
			currentFillAmount = targetFillAmount;
			UpdateMaterialFillAmount();
		}
	}

	public void Pour(float amount, bool animate = true)
	{
		targetFillAmount = Mathf.Clamp01(currentFillAmount - amount);
		
		if (animate && fillCoroutine != null)
		{
			StopCoroutine(fillCoroutine);
		}

		if (animate)
		{
			fillCoroutine = StartCoroutine(AnimatePour(targetFillAmount));
		}
		else
		{
			currentFillAmount = targetFillAmount;
			UpdateMaterialFillAmount();
		}
	}

	public void Fill(float amount, bool animate = true)
	{
		targetFillAmount = Mathf.Clamp01(currentFillAmount + amount);
		
		if (animate && fillCoroutine != null)
		{
			StopCoroutine(fillCoroutine);
		}

		if (animate)
		{
			fillCoroutine = StartCoroutine(AnimateFillAmount(targetFillAmount));
		}
		else
		{
			currentFillAmount = targetFillAmount;
			UpdateMaterialFillAmount();
		}
	}

	private IEnumerator AnimateFillAmount(float target)
	{
		float startAmount = currentFillAmount;
		float elapsed = 0f;
		float duration = Mathf.Abs(target - startAmount) / fillSpeed;

		while (elapsed < duration)
		{
			elapsed += Time.deltaTime;
			float t = elapsed / duration;
			float curveValue = fillCurve.Evaluate(t);
			currentFillAmount = Mathf.Lerp(startAmount, target, curveValue);
			UpdateMaterialFillAmount();
			yield return null;
		}

		currentFillAmount = target;
		UpdateMaterialFillAmount();
		fillCoroutine = null;
	}

	private IEnumerator AnimatePour(float target)
	{
		float startAmount = currentFillAmount;
		float elapsed = 0f;
		float duration = Mathf.Abs(startAmount - target) / pourSpeed;

		while (elapsed < duration)
		{
			elapsed += Time.deltaTime;
			float t = elapsed / duration;
			currentFillAmount = Mathf.Lerp(startAmount, target, t);
			UpdateMaterialFillAmount();
			yield return null;
		}

		currentFillAmount = target;
		UpdateMaterialFillAmount();
		fillCoroutine = null;
	}

	private void UpdateMaterialFillAmount()
	{
		if (instanceMaterial != null)
		{
			// Update shader properties
			instanceMaterial.SetFloat("_FillAmount", currentFillAmount);
			instanceMaterial.SetFloat("_WaterLevel", currentFillAmount);
			
			// Update 3D scale for proper volume
			Vector3 scale = transform.localScale;
			scale.y = currentFillAmount; // Scale height based on fill
			transform.localScale = scale;
			
			// Position to keep bottom aligned (pivot at bottom)
			Vector3 pos = transform.localPosition;
			pos.y = (currentFillAmount * tubeHeight) * 0.5f; // Center the scaled mesh
			transform.localPosition = pos;
		}
		
		// Update top surface position to always be at water level
		if (topSurfaceObject != null)
		{
			Vector3 topPos = topSurfaceObject.transform.localPosition;
			topPos.y = currentFillAmount * tubeHeight; // Position at top of water
			topSurfaceObject.transform.localPosition = topPos;
			
			// Show/hide top surface based on fill amount
			topSurfaceObject.SetActive(currentFillAmount > 0.01f);
		}
	}

	public float GetCurrentFillAmount()
	{
		return currentFillAmount;
	}

	public WaterColor GetCurrentColor()
	{
		return currentWaterColor;
	}

	public bool IsAnimating()
	{
		return fillCoroutine != null;
	}

	public void StopAnimation()
	{
		if (fillCoroutine != null)
		{
			StopCoroutine(fillCoroutine);
			fillCoroutine = null;
		}
	}
}
