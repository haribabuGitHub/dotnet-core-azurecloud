import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserInterfaceSectionComponent } from './user-interface-section.component';

describe('UserInterfaceSectionComponent', () => {
  let component: UserInterfaceSectionComponent;
  let fixture: ComponentFixture<UserInterfaceSectionComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ UserInterfaceSectionComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(UserInterfaceSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
