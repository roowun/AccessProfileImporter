export type ProfileExcelDto = {
  id?: number;
  name: string;
  description: string;
  profileId: string;
}

export type ImportResponse = {
  addedCount: number;
  updatedCount: number;
  message: string;
}
