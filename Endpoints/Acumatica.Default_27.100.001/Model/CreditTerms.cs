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
	/// Corresponds to the screen <c>CS206500</c> in the Acumatica ERP
	/// </summary>
	[DataContract]
	public class CreditTerms : Entity, ITopLevelEntity
	{

		#region Fields
		[DataMember(Name="DayFrom1", EmitDefaultValue=false)]
		public ShortValue? DayFrom1 { get; set; }

		[DataMember(Name="DayFrom2", EmitDefaultValue=false)]
		public ShortValue? DayFrom2 { get; set; }

		[DataMember(Name="DayTo1", EmitDefaultValue=false)]
		public ShortValue? DayTo1 { get; set; }

		[DataMember(Name="DayTo2", EmitDefaultValue=false)]
		public ShortValue? DayTo2 { get; set; }

		[DataMember(Name="Description", EmitDefaultValue=false)]
		public StringValue? Description { get; set; }

		[DataMember(Name="Discount", EmitDefaultValue=false)]
		public DecimalValue? Discount { get; set; }

		[DataMember(Name="DiscountDay", EmitDefaultValue=false)]
		public ShortValue? DiscountDay { get; set; }

		[DataMember(Name="DiscountType", EmitDefaultValue=false)]
		public StringSingleSelectValue? DiscountType { get; set; }

		[DataMember(Name="DueDateType", EmitDefaultValue=false)]
		public StringSingleSelectValue? DueDateType { get; set; }

		[DataMember(Name="DueDay1", EmitDefaultValue=false)]
		public ShortValue? DueDay1 { get; set; }

		[DataMember(Name="DueDay2", EmitDefaultValue=false)]
		public ShortValue? DueDay2 { get; set; }

		[DataMember(Name="InstallmentFrequency", EmitDefaultValue=false)]
		public StringSingleSelectValue? InstallmentFrequency { get; set; }

		[DataMember(Name="InstallmentMethod", EmitDefaultValue=false)]
		public StringSingleSelectValue? InstallmentMethod { get; set; }

		[DataMember(Name="InstallmentNumber", EmitDefaultValue=false)]
		public ShortValue? InstallmentNumber { get; set; }

		[DataMember(Name="InstallmentType", EmitDefaultValue=false)]
		public StringSingleSelectValue? InstallmentType { get; set; }

		[DataMember(Name="PrepaymentPercent", EmitDefaultValue=false)]
		public DecimalValue? PrepaymentPercent { get; set; }

		[DataMember(Name="PrepaymentRequired", EmitDefaultValue=false)]
		public BooleanValue? PrepaymentRequired { get; set; }

		[DataMember(Name="TermsID", EmitDefaultValue=false)]
		public StringValue? TermsID { get; set; }

		[DataMember(Name="VisibleTo", EmitDefaultValue=false)]
		public StringSingleSelectValue? VisibleTo { get; set; }

		#endregion

		#region Details
		[DataMember(Name="Installments", EmitDefaultValue=false)]
		public List<Installments>? Installments { get; set; }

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
			public const string Installments = "Installments";

			//Intentionally excluded
			//public const string All = "Files,Translations,Installments";
		}
		public virtual string GetEndpointPath()
		{
			return "entity/Default/27.100.001";
		}
	}
}