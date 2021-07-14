import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { CasemanagementSectionComponent } from './casemanagement-section.component';

describe('CasemanagementSectionComponent', () => {
  let component: CasemanagementSectionComponent;
  let fixture: ComponentFixture<CasemanagementSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ CasemanagementSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(CasemanagementSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
