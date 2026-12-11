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
	/// Corresponds to the screen <c>CR301000</c> in the Acumatica ERP
	/// <para>Key Fields: LeadID</para>
	/// </summary>
	[DataContract]
	public class Lead : Entity, ITopLevelEntity
	{

		#region Fields
		/// <summary>
		/// <para>DAC Field Name: ContactID</para>
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: Lead ID</para>
		/// Key Field
		/// </summary>
		[DataMember(Name="LeadID", EmitDefaultValue=false)]
		public IntValue? LeadID { get; set; }

		/// <summary>
		/// The status of the lead.
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>SQL Type: char(1)</para>
		/// </summary>
		[DataMember(Name="Status", EmitDefaultValue=false)]
		public StringSingleSelectValue? Status { get; set; }

		/// <summary>
		/// The reason why the Status field of this lead has been changed.
		/// <para>DAC Field Name: Resolution</para>
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>SQL Type: char(2)</para>
		/// </summary>
		[DataMember(Name="Reason", EmitDefaultValue=false)]
		public StringValue? Reason { get; set; }

		/// <summary>
		/// An alphanumeric string of up to 255 characters that describes the lead.This field is used to add any additional information about the lead.
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>SQL Type: nvarchar(255)</para>
		/// </summary>
		[DataMember(Name="Description", EmitDefaultValue=false)]
		public StringValue? Description { get; set; }

		/// <summary>
		/// The identifier of the contact that is associated with this lead.
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: Contact</para>
		/// </summary>
		[DataMember(Name="RefContactID", EmitDefaultValue=false)]
		public IntValue? RefContactID { get; set; }

		/// <summary>
		/// The identifier of the related business account.
		/// <para>DAC Field Name: BAccountID</para>
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: Business Account</para>
		/// </summary>
		[DataMember(Name="BusinessAccount", EmitDefaultValue=false)]
		public StringValue? BusinessAccount { get; set; }

		/// <summary>
		/// The identifier of the user responsible for the current document.If the WorkgroupID is specified, only a user that belongsto the specified workgroup can be used.
		/// <para>DAC Field Name: OwnerID</para>
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// </summary>
		[DataMember(Name="Owner", EmitDefaultValue=false)]
		public StringValue? Owner { get; set; }

		/// <summary>
		/// <para>DAC Field Name: OwnerID_description</para>
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// </summary>
		[DataMember(Name="OwnerEmployeeName", EmitDefaultValue=false)]
		public StringValue? OwnerEmployeeName { get; set; }

		/// <summary>
		/// The source of the lead.
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>SQL Type: char(1)</para>
		/// </summary>
		[DataMember(Name="Source", EmitDefaultValue=false)]
		public StringValue? Source { get; set; }

		/// <summary>
		/// The identifier of the campaign that resulted in creation of the contact.
		/// <para>DAC Field Name: CampaignID</para>
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: Source Campaign</para>
		/// <para>SQL Type: nvarchar(15)</para>
		/// </summary>
		[DataMember(Name="SourceCampaign", EmitDefaultValue=false)]
		public StringValue? SourceCampaign { get; set; }

		/// <summary>
		/// The duplicate status of the contact.
		/// <para>DAC Field Name: DuplicateStatus</para>
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>SQL Type: char(2)</para>
		/// </summary>
		[DataMember(Name="Duplicate", EmitDefaultValue=false)]
		public StringValue? Duplicate { get; set; }

		/// <summary>
		/// Specifies whether DuplicateStatus is equal to PossibleDuplicatedwhen the ContactDuplicate feature is enabled.
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: Duplicate Found</para>
		/// </summary>
		[DataMember(Name="DuplicateFound", EmitDefaultValue=false)]
		public BooleanValue? DuplicateFound { get; set; }

		/// <summary>
		/// <para>DAC Field Name: ClassID</para>
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: Lead Class</para>
		/// <para>SQL Type: nvarchar(10)</para>
		/// </summary>
		[DataMember(Name="LeadClass", EmitDefaultValue=false)]
		public StringValue? LeadClass { get; set; }

		/// <summary>
		/// The identifier of the workgroup responsible for the current document.
		/// <para>DAC Field Name: WorkgroupID</para>
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// </summary>
		[DataMember(Name="Workgroup", EmitDefaultValue=false)]
		public StringValue? Workgroup { get; set; }

		/// <summary>
		/// <para>DAC Field Name: WorkgroupID_description</para>
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// </summary>
		[DataMember(Name="WorkgroupDescription", EmitDefaultValue=false)]
		public StringValue? WorkgroupDescription { get; set; }

		/// <summary>
		/// The flag identified that the salesTerritoryID is filled automaticallybased on state and countryID or can be assigned manually.
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: Override Territory</para>
		/// </summary>
		[DataMember(Name="OverrideSalesTerritory", EmitDefaultValue=false)]
		public BooleanValue? OverrideSalesTerritory { get; set; }

		/// <summary>
		/// The reference to salesTerritoryID. If overrideSalesTerritoryis false then it's filled automaticallybased on state and countryID otherwise it's assigned by user.
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: Sales Territory</para>
		/// <para>SQL Type: nvarchar(15)</para>
		/// </summary>
		[DataMember(Name="SalesTerritoryID", EmitDefaultValue=false)]
		public StringValue? SalesTerritoryID { get; set; }

		/// <summary>
		/// Specifies whether the current contact is active and can be specified in documents.
		/// <para>DAC Field Name: IsActive</para>
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// </summary>
		/// <remarks>
		/// Only active contacts can be specified in such documents asCROpportunity, CRCase, CRQuote, PMQuote.The duplicate validation feature ContactDuplicate works only with active contacts.
		/// </remarks>
		[DataMember(Name="Active", EmitDefaultValue=false)]
		public BooleanValue? Active { get; set; }

		/// <summary>
		/// The person's preferred method of contact.
		/// <para>DAC Field Name: Method</para>
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: Contact Method</para>
		/// <para>SQL Type: varchar(1)</para>
		/// </summary>
		[DataMember(Name="ContactMethod", EmitDefaultValue=false)]
		public StringValue? ContactMethod { get; set; }

		/// <summary>
		/// Specifies (if set to true) that the contact should not be called.
		/// <para>DAC Field Name: NoCall</para>
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: Do Not Call</para>
		/// </summary>
		[DataMember(Name="DoNotCall", EmitDefaultValue=false)]
		public BooleanValue? DoNotCall { get; set; }

		/// <summary>
		/// Specifies (if set to true) that the email of the contact will not be involved in the mass email process.
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: No Marketing</para>
		/// </summary>
		[DataMember(Name="NoMarketing", EmitDefaultValue=false)]
		public BooleanValue? NoMarketing { get; set; }

		/// <summary>
		/// Specifies (if set to true) that the email of the contact will not be involved in the mass email process.This contact will not receive any notification emails.
		/// <para>DAC Field Name: NoEMail</para>
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: Do Not Email</para>
		/// </summary>
		[DataMember(Name="DoNotEmail", EmitDefaultValue=false)]
		public BooleanValue? DoNotEmail { get; set; }

		/// <summary>
		/// Specifies (if set to true) that the email of the contact will not be involved in the mass email process.
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: No Mass Mail</para>
		/// </summary>
		[DataMember(Name="NoMassMail", EmitDefaultValue=false)]
		public BooleanValue? NoMassMail { get; set; }

		/// <summary>
		/// The language in which the contact prefers to communicate.
		/// <para>DAC Field Name: LanguageID</para>
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: Language/Locale</para>
		/// <para>SQL Type: nvarchar(10)</para>
		/// </summary>
		[DataMember(Name="LanguageOrLocale", EmitDefaultValue=false)]
		public StringValue? LanguageOrLocale { get; set; }

		/// <summary>
		/// The first name of the person.
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: First Name</para>
		/// <para>SQL Type: nvarchar(50)</para>
		/// </summary>
		[DataMember(Name="FirstName", EmitDefaultValue=false)]
		public StringValue? FirstName { get; set; }

		/// <summary>
		/// The last name of the person.
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: Last Name</para>
		/// <para>SQL Type: nvarchar(100)</para>
		/// </summary>
		[DataMember(Name="LastName", EmitDefaultValue=false)]
		public StringValue? LastName { get; set; }

		/// <summary>
		/// The name of the company the contact works for.
		/// <para>DAC Field Name: FullName</para>
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: Account Name</para>
		/// <para>SQL Type: nvarchar(255)</para>
		/// </summary>
		[DataMember(Name="CompanyName", EmitDefaultValue=false)]
		public StringValue? CompanyName { get; set; }

		/// <summary>
		/// The job title of the person.
		/// <para>DAC Field Name: Salutation</para>
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: Job Title</para>
		/// <para>SQL Type: nvarchar(255)</para>
		/// </summary>
		[DataMember(Name="JobTitle", EmitDefaultValue=false)]
		public StringValue? JobTitle { get; set; }

		/// <summary>
		/// The email address of the contact.
		/// <para>DAC Field Name: EMail</para>
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>SQL Type: nvarchar(255)</para>
		/// </summary>
		[DataMember(Name="Email", EmitDefaultValue=false)]
		public StringValue? Email { get; set; }

		/// <summary>
		/// The phone type for the Phone1 field.
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: Phone 1 Type</para>
		/// <para>SQL Type: varchar(3)</para>
		/// </summary>
		[DataMember(Name="Phone1Type", EmitDefaultValue=false)]
		public StringValue? Phone1Type { get; set; }

		/// <summary>
		/// The phone number.
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: Phone 1</para>
		/// <para>SQL Type: nvarchar(50)</para>
		/// </summary>
		[DataMember(Name="Phone1", EmitDefaultValue=false)]
		public StringValue? Phone1 { get; set; }

		/// <summary>
		/// The phone type for the Phone2 field.
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: Phone 2 Type</para>
		/// <para>SQL Type: varchar(3)</para>
		/// </summary>
		[DataMember(Name="Phone2Type", EmitDefaultValue=false)]
		public StringValue? Phone2Type { get; set; }

		/// <summary>
		/// The second phone number.
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: Phone 2</para>
		/// <para>SQL Type: nvarchar(50)</para>
		/// </summary>
		[DataMember(Name="Phone2", EmitDefaultValue=false)]
		public StringValue? Phone2 { get; set; }

		/// <summary>
		/// The phone type for the Phone3 field.
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: Phone 3 Type</para>
		/// <para>SQL Type: varchar(3)</para>
		/// </summary>
		[DataMember(Name="Phone3Type", EmitDefaultValue=false)]
		public StringValue? Phone3Type { get; set; }

		/// <summary>
		/// The third phone number.
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: Phone 3</para>
		/// <para>SQL Type: nvarchar(50)</para>
		/// </summary>
		[DataMember(Name="Phone3", EmitDefaultValue=false)]
		public StringValue? Phone3 { get; set; }

		/// <summary>
		/// The phone type for the Fax field.
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: Fax Type</para>
		/// <para>SQL Type: varchar(3)</para>
		/// </summary>
		[DataMember(Name="FaxType", EmitDefaultValue=false)]
		public StringValue? FaxType { get; set; }

		/// <summary>
		/// The fax number.
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>SQL Type: nvarchar(50)</para>
		/// </summary>
		[DataMember(Name="Fax", EmitDefaultValue=false)]
		public StringValue? Fax { get; set; }

		/// <summary>
		/// The URL of the contact website.
		/// <para>DAC: PX.Objects.CR.CRLead</para>
		/// <para>Display Name: Web</para>
		/// <para>SQL Type: nvarchar(255)</para>
		/// </summary>
		[DataMember(Name="WebSite", EmitDefaultValue=false)]
		public StringValue? WebSite { get; set; }

		/// <summary>
		/// The date and time when the record was created.
		/// <para>DAC: PX.Objects.CR.CRPMTimeActivity</para>
		/// <para>Display Name: Created At</para>
		/// </summary>
		[DataMember(Name="CreatedDateTime", EmitDefaultValue=false)]
		public DateTimeValue? CreatedDateTime { get; set; }

		/// <summary>
		/// The ID of the user who created the record.
		/// <para>DAC: PX.Objects.CR.CRRelation</para>
		/// <para>Display Name: Creator</para>
		/// </summary>
		[DataMember(Name="CreatedByID", EmitDefaultValue=false)]
		public StringValue? CreatedByID { get; set; }

		/// <summary>
		/// The ID of the user who last modified the record.
		/// <para>DAC: PX.Objects.CR.CRRelation</para>
		/// <para>Display Name: Last Modified By</para>
		/// </summary>
		[DataMember(Name="LastModifiedByID", EmitDefaultValue=false)]
		public StringValue? LastModifiedByID { get; set; }

		/// <summary>
		/// The display name of the contact.Its value is made up of the LastName, FirstName, MidName, andTitle values. The format depends on the PersonNameFormat site setting.
		/// <para>DAC Field Name: DisplayName</para>
		/// <para>DAC: PX.Objects.CR.ContactAccount</para>
		/// <para>Display Name: Contact</para>
		/// <para>SQL Type: nvarchar(255)</para>
		/// </summary>
		/// <remarks>
		/// This field is changed when the fields it depends on are changed.
		/// </remarks>
		[DataMember(Name="LeadDisplayName", EmitDefaultValue=false)]
		public StringValue? LeadDisplayName { get; set; }

		[DataMember(Name="AssignDate", EmitDefaultValue=false)]
		public DateTimeValue? AssignDate { get; set; }

		[DataMember(Name="BusinessAccountAcctCD", EmitDefaultValue=false)]
		public StringValue? BusinessAccountAcctCD { get; set; }

		[DataMember(Name="DoNotFax", EmitDefaultValue=false)]
		public BooleanValue? DoNotFax { get; set; }

		[DataMember(Name="DoNotMail", EmitDefaultValue=false)]
		public BooleanValue? DoNotMail { get; set; }

		[DataMember(Name="MemberName", EmitDefaultValue=false)]
		public StringValue? MemberName { get; set; }

		[DataMember(Name="ParentAccount", EmitDefaultValue=false)]
		public StringValue? ParentAccount { get; set; }

		[DataMember(Name="StageID", EmitDefaultValue=false)]
		public StringValue? StageID { get; set; }

		[DataMember(Name="Title", EmitDefaultValue=false)]
		public StringValue? Title { get; set; }

		[DataMember(Name="LastModifiedDateTime", EmitDefaultValue=false)]
		public DateTimeValue? LastModifiedDateTime { get; set; }

		[DataMember(Name="NoteID", EmitDefaultValue=false)]
		public GuidValue? NoteID { get; set; }

		[DataMember(Name="ConvertedBy", EmitDefaultValue=false)]
		public StringValue? ConvertedBy { get; set; }

		[DataMember(Name="QualificationDate", EmitDefaultValue=false)]
		public DateTimeValue? QualificationDate { get; set; }

		#endregion

		#region LinkedEntities
		[DataMember(Name="Address", EmitDefaultValue=false)]
		public Address? Address { get; set; }

		[DataMember(Name="LeadActivityStatistics", EmitDefaultValue=false)]
		public LeadActivityStatistics? LeadActivityStatistics { get; set; }

		#endregion

		#region Details
		[DataMember(Name="Activities", EmitDefaultValue=false)]
		public List<ActivityDetail>? Activities { get; set; }

		[DataMember(Name="Attributes", EmitDefaultValue=false)]
		public List<AttributeValue>? Attributes { get; set; }

		[DataMember(Name="Campaigns", EmitDefaultValue=false)]
		public List<CampaignDetail>? Campaigns { get; set; }

		[DataMember(Name="Duplicates", EmitDefaultValue=false)]
		public List<DuplicateDetail>? Duplicates { get; set; }

		[DataMember(Name="MarketingLists", EmitDefaultValue=false)]
		public List<MarketingListDetail>? MarketingLists { get; set; }

		[DataMember(Name="Opportunity", EmitDefaultValue=false)]
		public List<LeadOpportunity>? Opportunity { get; set; }

		[DataMember(Name="Relations", EmitDefaultValue=false)]
		public List<RelationDetail>? Relations { get; set; }

		#endregion

		protected override string GetDebuggerDisplay()
		{
			return $"{nameof(Lead)} - \"{LeadID}\"";
		}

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
			public const string Activities = "Activities";
			public const string Address = "Address";
			public const string Attributes = "Attributes";
			public const string Campaigns = "Campaigns";
			public const string Duplicates = "Duplicates";
			public const string LeadActivityStatistics = "LeadActivityStatistics";
			public const string MarketingLists = "MarketingLists";
			public const string Opportunity = "Opportunity";
			public const string Relations = "Relations";

			//Intentionally excluded
			//public const string All = "Files,Translations,Activities,Address,Attributes,Campaigns,Duplicates,LeadActivityStatistics,MarketingLists,Opportunity,Relations";
		}
		public virtual string GetEndpointPath()
		{
			return "entity/Default/27.100.001";
		}
	}
}