import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { OfacSectionComponent } from './ofac-section.component';

describe('OfacSectionComponent', () => {
  let component: OfacSectionComponent;
  let fixture: ComponentFixture<OfacSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ OfacSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(OfacSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
