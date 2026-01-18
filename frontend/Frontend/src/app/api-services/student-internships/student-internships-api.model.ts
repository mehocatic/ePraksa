export interface StudentInternshipDto {
    id: number;
    internshipId: number;
    internshipName: string;
    companyName: string;
    location: string;
    durationMonths: number;
    applicationDate: string;
    statusId: number | null;
    statusName: string | null;
    motivationLetter: string | null;
}

export interface CreateStudentInternshipCommand {
    internshipId: number;
    motivationLetter: string;
}
