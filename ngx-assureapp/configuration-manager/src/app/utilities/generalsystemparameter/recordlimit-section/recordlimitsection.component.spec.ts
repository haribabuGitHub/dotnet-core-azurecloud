import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { RecordlimitsectionComponent } from './recordlimitsection.component';

describe('RecordlimitsectionComponent', () => {
  let component: RecordlimitsectionComponent;
  let fixture: ComponentFixture<RecordlimitsectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ RecordlimitsectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(RecordlimitsectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
