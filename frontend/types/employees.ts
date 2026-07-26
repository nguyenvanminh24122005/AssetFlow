export type Employee = {
  id: number;
  employeeCode: string;
  fullName: string;
  email: string | null;
  phoneNumber: string | null;
  department: string | null;
  position: string | null;
  isActive: boolean;
  createdAt: string;
  updatedAt: string | null;
};

export type EmployeeFormState = {
  employeeCode: string;
  fullName: string;
  email: string;
  phoneNumber: string;
  department: string;
  position: string;
};

export type CreateEmployeeRequest = {
  employeeCode: string;
  fullName: string;
  email: string;
  phoneNumber: string;
  department: string;
  position: string;
};

export type UpdateEmployeeRequest = {
  employeeCode: string;
  fullName: string;
  email: string;
  phoneNumber: string;
  department: string;
  position: string;
  isActive: boolean;
};

export type PagedEmployeeResponse = {
  items: Employee[];
  pageNumber: number;
  pageSize: number;
  totalItems: number;
  totalPages: number;
  totalEmployees: number;
  activeCount: number;
  inactiveCount: number;
  departmentCount: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
};
