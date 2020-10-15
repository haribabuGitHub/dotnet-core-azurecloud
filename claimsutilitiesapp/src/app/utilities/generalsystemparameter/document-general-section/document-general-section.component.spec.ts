import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { DocumentGeneralSectionComponent } from './document-general-section.component';

describe('DocumentGeneralSectionComponent', () => {
  let component: DocumentGeneralSectionComponent;
  let fixture: ComponentFixture<DocumentGeneralSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ DocumentGeneralSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(DocumentGeneralSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
