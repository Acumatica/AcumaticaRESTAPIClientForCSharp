using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

using Newtonsoft.Json;

using Acumatica.RESTClient.Client;
using Acumatica.RESTClient.ContractBasedApi;
using Acumatica.RESTClient.ContractBasedApi.Model;

namespace Acumatica.Default_27_100_001.Model
{
	/// <summary>
	/// Corresponds to the screen <c>CS207100</c> in the Acumatica ERP
	/// </summary>
	[DataContract]
	public class ChecklistTask : Entity, ITopLevelEntity
	{

		#region Fields
		[DataMember(Name="ChecklistID", EmitDefaultValue=false)]
		public GuidValue? ChecklistID { get; set; }

		[DataMember(Name="TaskID", EmitDefaultValue=false)]
		public GuidValue? TaskID { get; set; }

		[DataMember(Name="Name", EmitDefaultValue=false)]
		public StringValue? Name { get; set; }

		[DataMember(Name="Category", EmitDefaultValue=false)]
		public StringValue? Category { get; set; }

		[DataMember(Name="Type", EmitDefaultValue=false)]
		public StringSingleSelectValue? Type { get; set; }

		[DataMember(Name="SortOrder", EmitDefaultValue=false)]
		public IntValue? SortOrder { get; set; }

		[DataMember(Name="Status", EmitDefaultValue=false)]
		public StringValue? Status { get; set; }

		[DataMember(Name="Assignee", EmitDefaultValue=false)]
		public IntValue? Assignee { get; set; }

		[DataMember(Name="Approver", EmitDefaultValue=false)]
		public IntValue? Approver { get; set; }

		[DataMember(Name="DueDate", EmitDefaultValue=false)]
		public DateTimeValue? DueDate { get; set; }

		[DataMember(Name="CompleteDate", EmitDefaultValue=false)]
		public DateTimeValue? CompleteDate { get; set; }

		[DataMember(Name="ApprovedOnDate", EmitDefaultValue=false)]
		public DateTimeValue? ApprovedOnDate { get; set; }

		[DataMember(Name="Instructions", EmitDefaultValue=false)]
		public StringValue? Instructions { get; set; }

		[DataMember(Name="AIResponse", EmitDefaultValue=false)]
		public StringValue? AIResponse { get; set; }

		[DataMember(Name="AIResponseSummary", EmitDefaultValue=false)]
		public StringValue? AIResponseSummary { get; set; }

		[DataMember(Name="AIResponseLastUpdated", EmitDefaultValue=false)]
		public DateTimeValue? AIResponseLastUpdated { get; set; }

		[DataMember(Name="FinancialPeriod", EmitDefaultValue=false)]
		public StringValue? FinancialPeriod { get; set; }

		[DataMember(Name="Company", EmitDefaultValue=false)]
		public IntValue? Company { get; set; }

		#endregion

		/// <summary>
		/// Names that can be passed in the <c>$expand</c> parameter.
		/// <para>This endpoint uses system contract 5, where a nested entity is expanded
		/// as <c>Parent($expand=Child)</c> rather than <c>Parent/Child</c>, so only the names
		/// that can be expanded directly on this entity are listed here. Use the nested
		/// entity's own <c>Expand</c> class for the inner names.</para>
		/// </summary>
		public static class Expand
		{
			public const string Files = "Files";
			public const string Translations = "Translations";

			//Intentionally excluded
			//public const string All = "Files,Translations";
		}
		public virtual string GetEndpointPath()
		{
			return "entity/Default/27.100.001";
		}
	}
}