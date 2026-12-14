using System.Collections.Generic;
using ext.billing.ui;
using form;
using java.lang;
using kairo.unity.ui;
using system.billing.ui;

namespace ext.billing.form;

public class FundSettlementForm : MyFormBase, JRunnable
{
	public const int FORMID_FUND_SETTLEMENT = 903;

	private int processStep_;

	private JThread th_;

	private List<ext.billing.ui.Receipt> receiptList_;

	private int value1_;

	private BillingItem item_;

	private BillingManager bm_;

	public override string ToString()
	{
		return null;
	}

	public FundSettlementForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	public void Run()
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
