using System;
using Acumatica.RESTClient.Client;
using Acumatica.Default_27_100_001.Model;

namespace Acumatica.Default_27_100_001.Api
{
	[Obsolete("For backward compatibility")]
	public class WorkClassCompensationCodeApi : BaseEndpointApi<WorkClassCompensationCode>
	{
		public WorkClassCompensationCodeApi(ApiClient client) : base(client)
		{ }
	}
}