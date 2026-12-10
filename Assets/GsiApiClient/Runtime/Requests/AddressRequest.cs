using System;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace GsiApiClient.Runtime.Requests
{
    internal class AddressRequest : RequestBase
    {
        private const string BaseUrl = "https://mreversegeocoder.gsi.go.jp/reverse-geocoder/LonLatToAddress";

        // HttpClient はリクエストごとに生成するとソケットを使い切る恐れがあるため共有する
        private static readonly HttpClient Http = new();

        private AddressJsonData[] _municdData;

        internal async UniTask<(bool ok, Address value)> GetAsync(double latitude, double longitude, CancellationToken ct = default)
        {
            try
            {
                // 小数点がカンマになるロケールでも正しいURLになるよう、InvariantCulture で書式化する
                var lat = latitude.ToString(CultureInfo.InvariantCulture);
                var lon = longitude.ToString(CultureInfo.InvariantCulture);
                var url = $"{BaseUrl}?lat={Uri.EscapeDataString(lat)}&lon={Uri.EscapeDataString(lon)}";

                using var response = await Http.GetAsync(url, ct);
                if (!response.IsSuccessStatusCode)
                {
                    return (false, default);
                }

                var json = await response.Content.ReadAsStringAsync();
                var addressResults = JsonUtility.FromJson<ResponseRoot>(json).results;
                var cityCode = addressResults.muniCd;
                var lv01Nm = addressResults.lv01Nm;

                _municdData ??= JsonUtility.FromJson<MunicdJson>(Resources.Load<TextAsset>("municd").text).array;

                var addressData = _municdData.FirstOrDefault(x => cityCode == x.muniCd);
                return (true, new Address
                {
                    CityCode = cityCode,
                    Prefecture = addressData.prefecture,
                    City = addressData.city,
                    Lv01Nm = lv01Nm
                });
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                // 呼び出し側からのキャンセルは握りつぶさずに伝える
                throw;
            }
            catch (Exception)
            {
                return (false, default);
            }
        }

        [Serializable]
        private struct ResponseRoot
        {
            public Lon2LatAddressResponse results;
        }

        [Serializable]
        private struct Lon2LatAddressResponse
        {
            public int muniCd;
            public string lv01Nm;
        }
    }
}
