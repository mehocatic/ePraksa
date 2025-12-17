export interface CurrentUserDto {
  userId: number;
  email: string;
  isAdmin: boolean;
  isCompany: boolean;
  isStudent: boolean;
  tokenVersion: number;
}
