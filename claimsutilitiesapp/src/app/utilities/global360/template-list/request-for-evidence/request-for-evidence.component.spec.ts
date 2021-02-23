import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { RequestForEvidenceComponent } from './request-for-evidence.component';

describe('RequestForEvidenceComponent', () => {
  let component: RequestForEvidenceComponent;
  let fixture: ComponentFixture<RequestForEvidenceComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ RequestForEvidenceComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(RequestForEvidenceComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
