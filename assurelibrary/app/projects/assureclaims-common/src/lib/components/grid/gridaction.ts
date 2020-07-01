export enum Action {
  SAVE,
  RESTORE,
  EXCEL,
  PDF,
  EDIT,
  VISIBILTY,
  REFRESH
}

export const gridaction = [
  {
    value: Action.SAVE,
    iconName: 'save',
    label: 'save'
  },
  {
    value: Action.EDIT,
    iconName: 'create',
    label: 'edit'
  },
  {
    value: Action.RESTORE,
    iconName: 'restore',
    label: 'reload'
  },
  {
    value: Action.VISIBILTY,
    iconName: 'remove_red_eye',
    label: 'hideshow',
  },
  {
    value: Action.PDF,
    iconName: 'picture_as_pdf',
    label: 'pdf'
  },
  {
    value: Action.EXCEL,
    iconName: 'insert_drive_file',
    label: 'excel'
  },
];

export enum PagingAction {
  First,
  Next,
  Prev,
  Last
}


