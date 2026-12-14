using UnityEngine.Purchasing;
using java.io;
using kairo.unity.util;
using system.billing.util;

namespace ext.billing.ui;

public class Receipt
{
	private enum State
	{
		None = 0,
		Consume = 1
	}

	private SecureString productID_;

	private SecureString receipt_;

	private SecureInt state_;

	private ProductType productType_;

	public bool fundSettlement_;

	public SecureLong purchaseTime_;

	private int IsTicketProductTmp_;

	private Receipt()
	{
	}

	public Receipt(Product p, string receipt = null)
	{
	}

	public override bool Equals(object o)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public void Copy(Receipt r)
	{
	}

	public Purchase GetPurchase()
	{
		return null;
	}

	public void Consume()
	{
	}

	public bool IsConsume()
	{
		return false;
	}

	public string GetJson()
	{
		return null;
	}

	public string GetJsonParam(string tag)
	{
		return null;
	}

	public string GetReceipt()
	{
		return null;
	}

	public string GetProductID()
	{
		return null;
	}

	public ProductType GetProductType()
	{
		return ProductType.Consumable;
	}

	public string GetOrderId()
	{
		return null;
	}

	public bool IsTicketProduct()
	{
		return false;
	}

	public static void DebugVerificationReceipt(string token)
	{
	}

	public void DebugVerificationReceipt()
	{
	}

	public void Save(OutputStream os)
	{
	}

	public static Receipt Load(InputStream ism)
	{
		return null;
	}
}
