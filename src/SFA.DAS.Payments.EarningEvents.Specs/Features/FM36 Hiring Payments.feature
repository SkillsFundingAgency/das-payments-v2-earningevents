@fm36HiringPayments
Feature: FM36 Hiring Payments

PV2-4329
As the Payments Service
I want to include stored employer hiring payments when processing a non-levy FM36 learner
So that the hiring payments are paid to the provider alongside the learner's normal earnings

Scenario: Eligible non-levy learner with stored hiring payments has them included in the learner's earnings
	Given an FM36 apprenticeship learner who started on 2026-10-01 aged 18 at the start of learning
	And the stored earnings are for a NonLevy employer
	And the following hiring payment earnings are stored for the learner
		| Delivery Period | Earning Type                | Amount |
		| 3               | FirstEmployerHiringPayment  | 500    |
		| 3               | SecondEmployerHiringPayment | 250    |
	When the learner is processed by Earning Events
	Then the learner's earnings include the stored hiring payments
		| Delivery Period | Earning Type                | Amount |
		| 3               | FirstEmployerHiringPayment  | 500    |
		| 3               | SecondEmployerHiringPayment | 250    |

Scenario: Eligible non-levy learner with no stored hiring payments is given none
	Given an FM36 apprenticeship learner who started on 2026-10-01 aged 18 at the start of learning
	And no hiring payment earnings are stored for the learner
	When the learner is processed by Earning Events
	Then the learner's earnings do not include any hiring payments

Scenario: Eligible non-levy learner with stored earnings that contain no hiring payments is given none
	Given an FM36 apprenticeship learner who started on 2026-10-01 aged 18 at the start of learning
	And the stored earnings are for a NonLevy employer
	And the following hiring payment earnings are stored for the learner
		| Delivery Period | Earning Type | Amount |
		| 3               | Learning     | 400    |
	When the learner is processed by Earning Events
	Then the learner's earnings do not include any hiring payments

Scenario: Learner aged 25 or over is not given hiring payments
	Given an FM36 apprenticeship learner who started on 2026-10-01 aged 25 at the start of learning
	And the stored earnings are for a NonLevy employer
	And the following hiring payment earnings are stored for the learner
		| Delivery Period | Earning Type               | Amount |
		| 3               | FirstEmployerHiringPayment | 500    |
	When the learner is processed by Earning Events
	Then the learner's earnings do not include any hiring payments

Scenario: Learner starting before 1 October 2026 is not given hiring payments
	Given an FM36 apprenticeship learner who started on 2026-09-30 aged 18 at the start of learning
	And the stored earnings are for a NonLevy employer
	And the following hiring payment earnings are stored for the learner
		| Delivery Period | Earning Type               | Amount |
		| 3               | FirstEmployerHiringPayment | 500    |
	When the learner is processed by Earning Events
	Then the learner's earnings do not include any hiring payments

Scenario: Learner with a levy employer is not given hiring payments
	Given an FM36 apprenticeship learner who started on 2026-10-01 aged 18 at the start of learning
	And the stored earnings are for a Levy employer
	And the following hiring payment earnings are stored for the learner
		| Delivery Period | Earning Type               | Amount |
		| 3               | FirstEmployerHiringPayment | 500    |
	When the learner is processed by Earning Events
	Then the learner's earnings do not include any hiring payments

Scenario: Hiring payments for future delivery periods are not included in the learner's earnings
	Given an FM36 apprenticeship learner who started on 2026-10-01 aged 18 at the start of learning
	And the stored earnings are for a NonLevy employer
	And the following hiring payment earnings are stored for the learner
		| Delivery Period | Earning Type                | Amount |
		| 3               | FirstEmployerHiringPayment  | 500    |
		| 5               | SecondEmployerHiringPayment | 250    |
	When the learner is processed by Earning Events
	Then the learner's earnings include the stored hiring payments
		| Delivery Period | Earning Type               | Amount |
		| 3               | FirstEmployerHiringPayment | 500    |
	And the learner's earnings do not include hiring payments for delivery period 5

Scenario: Hiring payments for past delivery periods are included in the learner's earnings
	Given an FM36 apprenticeship learner who started on 2026-10-01 aged 18 at the start of learning
	And the stored earnings are for a NonLevy employer
	And the following hiring payment earnings are stored for the learner
		| Delivery Period | Earning Type                | Amount |
		| 2               | FirstEmployerHiringPayment  | 500    |
		| 3               | SecondEmployerHiringPayment | 250    |
	When the learner is processed by Earning Events
	Then the learner's earnings include the stored hiring payments
		| Delivery Period | Earning Type                | Amount |
		| 2               | FirstEmployerHiringPayment  | 500    |
		| 3               | SecondEmployerHiringPayment | 250    |

Scenario: Stored earnings for a short course give the learner no hiring payments
	Given an FM36 apprenticeship learner who started on 2026-10-01 aged 18 at the start of learning
	And the stored earnings are for a NonLevy employer
	And the stored earnings have the course type ShortCourse
	And the following hiring payment earnings are stored for the learner
		| Delivery Period | Earning Type               | Amount |
		| 3               | FirstEmployerHiringPayment | 500    |
	When the learner is processed by Earning Events
	Then the learner's earnings do not include any hiring payments
