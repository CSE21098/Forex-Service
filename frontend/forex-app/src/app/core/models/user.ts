export interface User {
  id: number;
  fullName: string;
  email: string;
  role: 'User' | 'Admin';
}

export interface TokenResponse {
  token: string;
  fullName: string;
  email: string;
  role: string;
  expiresAt: string;
}

export interface LoginDto {
  email: string;
  password: string;
}

export interface RegisterDto {
  fullName: string;
  email: string;
  password: string;
}
