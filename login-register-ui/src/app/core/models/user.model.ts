export interface UserDto {
  id: string;
  username: string;
  email: string;
  fullName: string;
  role: 'Administrator' | 'User';
  isActive: boolean;
  
  // Auditing fields
  createdOn: string;
  createdBy: string;
  updatedOn: string | null;
  updatedBy: string | null;
}

export interface TokenDto {
  token: string;
  username: string;
  email: string;
  fullName: string;
  role: 'Administrator' | 'User';
}
