using UnityEngine.Purchasing;

namespace ext.billing.ui;

public class Util
{
	public class JsonParam
	{
		public const string ORDER_ID = "orderId";

		public const string PACKAGE_NAME = "packageName";

		public const string PRODUCT_ID = "productId";

		public const string PURCHASE_TIME = "purchaseTime";

		public const string PURCHASE_STATE = "purchaseState";

		public const string DEVELOPER_PAYLOAD = "developerPayload";

		public const string TOKEN = "token";

		public const string PURCHASE_TOKEN = "purchaseToken";

		public const string SIGNATURE = "signature";
	}

	private static byte[] passKey_;

	public static string PasswordEncode(byte[] src)
	{
		return null;
	}

	public static string PasswordEncode(string src)
	{
		return null;
	}

	public static byte[] PasswordDecodeToBytes(string src)
	{
		return null;
	}

	public static string PasswordDecodeToString(string src)
	{
		return null;
	}

	public static string GetItemType(Product p)
	{
		return null;
	}

	public static string GetItemType(ProductType type)
	{
		return null;
	}

	public static string GetItemType(int type)
	{
		return null;
	}

	public static string GetDetailJson(Product p)
	{
		return null;
	}

	public static string Json(string type, string value)
	{
		return null;
	}

	public static string MakeJson(string[] list)
	{
		return null;
	}

	public static string AdjustJson(Product p)
	{
		return null;
	}

	public static string AdjustJson(string receipt, string productID, string iOSPurchaseTime = "0")
	{
		return null;
	}

	public static string ReadJSon(string json, string key)
	{
		return null;
	}

	public static string ChangeiOSProductID(string productID)
	{
		return null;
	}
}
