void Highest_float(float blending, float height1, float height2, float height3, out float height)
	{
		height = max(max(height1, height2), height3);
	}

void Blend2Heights_float(float blending, float height1, float height2, out float blend)
	{
		float height_start = max(height1, height2) - blending;
		float b1 = max(height1 - height_start, 0);
		float b2 = max(height2 - height_start, 0);

		blend = ((height1 * b1) + (height2 * b2))/ (b1 + b2);
	}

void Blend3Heights_float(float blending, float height1, float height2, float height3, out float blend)
	{
		float height_start = max(max(height1, height2), height3) - blending;
		float b1 = max(height1 - height_start, 0);
		float b2 = max(height2 - height_start, 0);
		float b3 = max(height3 - height_start, 0);

		blend = ((height1 * b1) + (height2 * b2) + (height3 * b3))/ (b1 + b2 + b3);
	}

void blend2FloatsFromInputs_float(float blending, float input1, float height1, float input2, float height2, out float blend)
	{
		float height_start = max(height1, height2) - blending;
		float b1 = max(height1 - height_start, 0);
		float b2 = max(height2 - height_start, 0);

		blend = ((input1 * b1) + (input2 * b2)) / (b1 + b2);
	}

void blend3FloatsFromInputs_float(float blending, float input1, float height1, float input2, float height2, float input3, float height3, out float blend)
	{
		float height_start = max(max(height1, height2), height3) - blending;
		float b1 = max(height1 - height_start, 0);
		float b2 = max(height2 - height_start, 0);
		float b3 = max(height3 - height_start, 0);

		blend = ((input1 * b1) + (input2 * b2) + (input3 * b3))/ (b1 + b2 + b3);
	}

void blend2Float3sFromInputs_float(float blending, float3 tex1, float height1, float3 tex2, float height2, out float3 blend)
	{
		float height_start = max(height1, height2) - blending;
		float b1 = max(height1 - height_start, 0);
		float b2 = max(height2 - height_start, 0);

		blend = ((tex1 * b1) + (tex2 * b2))/ (b1 + b2);
	}

void blend3Float3sFromInputs_float(float blending, float3 tex1, float height1, float3 tex2, float height2, float3 tex3, float height3, out float3 blend)
	{
		float height_start = max(max(height1, height2), height3) - blending;
		float b1 = max(height1 - height_start, 0);
		float b2 = max(height2 - height_start, 0);
		float b3 = max(height3 - height_start, 0);

		blend = ((tex1 * b1) + (tex2 * b2) + (tex3 * b3))/ (b1 + b2 + b3);
	}

void blend2Float4sFromInputs_float(float blending, float4 tex1, float height1, float4 tex2, float height2, out float4 blend)
	{
		float height_start = max(height1, height2) - blending;
		float b1 = max(height1 - height_start, 0);
		float b2 = max(height2 - height_start, 0);

		blend = ((tex1 * b1) + (tex2 * b2))/ (b1 + b2);
	}

void blend3Float4sFromInputs_float(float blending, float4 tex1, float height1, float4 tex2, float height2, float4 tex3, float height3, out float4 blend)
	{
		float height_start = max(max(height1, height2), height3) - blending;
		float b1 = max(height1 - height_start, 0);
		float b2 = max(height2 - height_start, 0);
		float b3 = max(height3 - height_start, 0);

		blend = ((tex1 * b1) + (tex2 * b2) + (tex3 * b3))/ (b1 + b2 + b3);
	}

void getBaseAlbedo_float(float4 tex, float distance, float split, float noise, out float4 albedo)
	{
		albedo = tex * step(distance, split * (1 + noise));
	}

void getBlendedAlbedo_float(float4 tex1, float4 tex2, float blend, float split1, float split2, float noise, float distance, out float4 albedo)
	{
		albedo = lerp(tex1, tex2, blend * smoothstep(split1 * (1 + noise), split2 * (1 + noise), distance)) * step(split1 * (1 + noise), distance) * step(distance, split2 * (1 + noise));
	}

void getTopAlbedo_float(float4 tex, float split, float noise, float distance, out float4 albedo)
	{
		albedo = tex * step(split * (1 + noise), distance);
	}