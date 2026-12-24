using System.Collections.Generic;

using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class Materials
{
    private Dictionary<string, AsyncOperationHandle<Material>> materialMap;

    public Material GetMaterial(string matName) {
        if (this.materialMap == null) {
            this.materialMap = new();
        }

        if (this.materialMap.ContainsKey(matName)) {
            return this.materialMap[matName].Result;
        }
        else {
            AsyncOperationHandle<Material> handle = Addressables.LoadAssetAsync<Material>(matName + ".mat");
            handle.WaitForCompletion();

            if (handle.Status == AsyncOperationStatus.Succeeded) {
                this.materialMap[matName] = handle;
                return handle.Result;
            }
        }

        throw new System.Exception();
    }
}
