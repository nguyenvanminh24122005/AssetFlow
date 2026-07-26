export type HandoverItem = {
  id: number;
  assetId: number;
  assetCode: string;
  assetName: string;
  serialNumber: string | null;
  conditionAtHandoverValue: number;
  conditionAtHandover: string;
  handoverNote: string | null;
  returnedAt: string | null;
  conditionAtReturnValue: number | null;
  conditionAtReturn: string | null;
  returnNote: string | null;
  isReturned: boolean;
};

export type AssetHandover = {
  id: number;
  handoverCode: string;
  employeeId: number;
  employeeCode: string;
  employeeName: string;
  department: string | null;
  handoverDate: string;
  statusValue: number;
  status: string;
  note: string | null;
  createdAt: string;
  updatedAt: string | null;
  totalAssets: number;
  returnedAssets: number;
  items: HandoverItem[];
};

export type HandoverStatusFilter =
  | "all"
  | "Draft"
  | "Completed"
  | "PartiallyReturned"
  | "Returned"
  | "Cancelled";
export type AssetConditionValue = 1 | 2 | 3 | 4;

export type CreateHandoverItemRequest = {
  assetId: number;
  conditionAtHandover: AssetConditionValue;
  handoverNote: string | null;
};

export type CreateHandoverRequest = {
  handoverCode: string;
  employeeId: number;
  handoverDate: string;
  note: string | null;
  items: CreateHandoverItemRequest[];
};

export type HandoverFormState = {
  handoverCode: string;
  employeeId: string;
  handoverDate: string;
  note: string;
};
export type ReturnAssetRequest = {
  conditionAtReturn: AssetConditionValue;
  returnNote: string | null;
};

export type PagedAssetHandoverResponse = {
  items: AssetHandover[];
  pageNumber: number;
  pageSize: number;
  totalItems: number;
  totalPages: number;
  totalHandovers: number;
  draftCount: number;
  activeCount: number;
  returnedCount: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
};
