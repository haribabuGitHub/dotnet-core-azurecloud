import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { Digital360SectionComponent } from './digital360-section.component';

describe('Digital360SectionComponent', () => {
  let component: Digital360SectionComponent;
  let fixture: ComponentFixture<Digital360SectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ Digital360SectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(Digital360SectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
