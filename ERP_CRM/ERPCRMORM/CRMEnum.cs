

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.CRM.ORM
{
	public class CRMEnum
    {

	}
	

	//Master Types
    public enum ENCRMMasterType
    {
		LeadSource = 35,
		LeadMode = 36,
		IndustryType = 37,
		PurposeOfLead = 38,
		LeadStatus = 39,
		DemoMode = 40,
		MeetingMode = 41,
		DealStage = 42,
		DealStatus = 43,
		CustomerType = 44,
		IDType = 45,
		SupportStatus = 46,
		ActivityStatus = 47,
		Salutation = 48,
		MailStatus = 49,
		TypeOfSupport = 50,
		SupportStage = 51,
		SupportMode = 52,
		SupportResponse = 53,
		SupportPotential = 54,
		ChangeType = 55,
		ChangeStatus = 56,
		TaskStatus = 57,
		Priority  = 58
	}

	//Master Values
	public enum ENMVLeadSource
	{
		Advertisement = 1,
		Internet = 2,
		CustomerReference = 3
	}
	public enum ENMVLeadMode
	{
		Telephone = 4,
		WalkIn = 5
	}
	public enum ENMVIndustryType
	{
		None = 6,
		Small = 7,
		Medium = 8
	}
	public enum ENMVPurposeOfLead
	{
		None = 9,
		ProductEnquiry = 10
	}
	public enum ENMVLeadStatus
	{
		Open = 11,
		Pending = 12,
		Close = 13
	}
	public enum ENMVDemoMode
	{
		None = 14
	}
	public enum ENMVMeetingMode
	{
		None = 15
	}
	public enum ENMVDealStage
	{
	}
	public enum ENMVDealStatus
	{
		Open = 16,
		Pending = 17,
		Close = 18
	}
	public enum ENMVCustomerType
	{
		None = 19
	}
	public enum ENMVIDType
	{
		None = 20
	}
	public enum ENMVSupportStatus
	{
		Open = 21,
		Pending = 22,
		Close = 23
	}
	public enum ENMVActivityStatus
	{
		Open = 24,
		Pending = 25,
		Close = 26
	}
	public enum ENMVSalutation
	{
		Mr = 27,
		Mrs = 28,
		Ms = 29,
		Miss = 30
	}
	public enum ENMVMailStatus
	{
		Sent = 31,
		Pending = 32,
		NotSent = 33
	}
	public enum ENMVTypeOfSupport
	{
		None = 34
	}
	public enum ENMVSupportStage
	{
	}
	public enum ENMVSupportMode
	{
		Telephone = 35,
		WalkIn = 36
	}
	public enum ENMVSupportResponse
	{
		WillContact = 37,
		WillArrangeADemo = 38,
		WillArrangeAMeeting = 39
	}
	public enum ENMVSupportPotential
	{
		Hot = 40,
		Warm = 41,
		Cold = 42
	}
	public enum ENMVChangeType
	{
		None = 43,
		Limitation = 44
	}
	public enum ENMVChangeStatus
	{
		Open = 45,
		Pending = 46,
		Close = 47
	}
	public enum ENMVTaskStatus
	{
		Open = 48,
		Pending = 49,
		Close = 50
	}
	public enum ENMVPriority
	{
		None = 51
	}
}