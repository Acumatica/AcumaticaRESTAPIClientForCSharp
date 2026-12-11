using System;
using Acumatica.RESTClient.Client;
using Acumatica.Default_27_100_001.Model;

namespace Acumatica.Default_27_100_001.Api
{
	[Obsolete("For backward compatibility")]
	public class KitSpecificationApi : BaseEndpointApi<KitSpecification>
	{
		public KitSpecificationApi(ApiClient client) : base(client)
		{ }
	}
}