using System;
using Acumatica.RESTClient.Client;
using Acumatica.Default_27_100_001.Model;

namespace Acumatica.Default_27_100_001.Api
{
	[Obsolete("For backward compatibility")]
	public class AccountDetailsForPeriodInquiryApi : BaseEndpointApi<AccountDetailsForPeriodInquiry>
	{
		public AccountDetailsForPeriodInquiryApi(ApiClient client) : base(client)
		{ }
	}
}