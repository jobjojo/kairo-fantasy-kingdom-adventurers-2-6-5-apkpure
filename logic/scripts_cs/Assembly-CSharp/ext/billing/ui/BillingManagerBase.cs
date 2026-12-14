using System.Collections.Generic;
using UnityEngine.Purchasing;
using java.io;
using java.lang;
using system;
using system.billing.ui;
using system.billing.util;

namespace ext.billing.ui;

public abstract class BillingManagerBase : IStoreListener, JRunnable
{
	private enum PurchaseFlowState
	{
		None = 0,
		Run = 1,
		Cancel = 2,
		Complete = 3,
		Faild = 4
	}

	public enum RestoreFlowState
	{
		None = 0,
		Run = 1,
		Complete = 2,
		Faild = 3
	}

	public const int VERSION = 101;

	private static IStoreController m_StoreController;

	private static IExtensionProvider m_StoreExtensionProvider;

	private static List<Receipt> receipts_;

	private static KairoService ks_;

	public static string TICKET_PRODUCT;

	private static PurchaseFlowState purchaseFlowState_;

	private static Purchase ProcessPurchaseResult_;

	public static RestoreFlowState restoreFlowState_;

	public void Init(string[][] dat, string ticketProduct, string[] subscription)
	{
	}

	public void InitializePurchasing(string[][] dat, string ticketProduct, string[] subscription)
	{
	}

	private static bool IsInitialized()
	{
		return false;
	}

	public static Purchase LaunchPurchaseFlow(string productId)
	{
		return null;
	}

	public static void RestorePurchases()
	{
	}

	public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
	{
	}

	public void OnInitializeFailed(InitializationFailureReason error)
	{
	}

	public void OnInitializeFailed(InitializationFailureReason error, string message)
	{
	}

	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
	{
		return PurchaseProcessingResult.Complete;
	}

	public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
	{
	}

	public static Inventory QueryInventory(bool querySkuDetails, List<string> moreItemSkus, List<string> moreSubsSkus = null)
	{
		return null;
	}

	public static bool ConsumeItem(Purchase purchase)
	{
		return false;
	}

	public static Receipt SearchReceipt(string json)
	{
		return null;
	}

	public static ProductType GetProductType(string productID)
	{
		return ProductType.Consumable;
	}

	public static List<Receipt> GetFundSettlementItems()
	{
		return null;
	}

	public static bool ExistFundSettlement()
	{
		return false;
	}

	public static Purchase SetFundSettlement(Purchase purchase)
	{
		return null;
	}

	private static Purchase SetTime(Receipt receipt)
	{
		return null;
	}

	private static string GetUnityJson(string json, string orderId)
	{
		return null;
	}

	public static bool IsFundSettlement(Purchase purchase)
	{
		return false;
	}

	public void RunFundSettlement(BillingItem item, Purchase purchase)
	{
	}

	public bool CheckMaintenance()
	{
		return false;
	}

	public void Save(OutputStream os)
	{
	}

	public void Load(InputStream ism)
	{
	}

	public void Run()
	{
	}
}
