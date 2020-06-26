export class Lookup {
}

export enum ELookupType {
  SINGLE,
  MULTI
}

export enum Mode {
  SELECT,
  GRID
}

export enum GridMode {
  SELECT,
  MODAl
}


export interface Code {
  Id: number;
  Table: string;
  ShortCode: string;
  Desc: string;
}

export enum EUserLookupOptions
{
  MyUsers,
  Users,
  Groups
}
