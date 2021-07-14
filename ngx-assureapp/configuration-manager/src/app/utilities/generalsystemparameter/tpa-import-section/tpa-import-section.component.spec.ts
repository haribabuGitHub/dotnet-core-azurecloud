import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { TpaImportSectionComponent } from './tpa-import-section.component';

describe('TpaImportSectionComponent', () => {
  let component: TpaImportSectionComponent;
  let fixture: ComponentFixture<TpaImportSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ TpaImportSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(TpaImportSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
